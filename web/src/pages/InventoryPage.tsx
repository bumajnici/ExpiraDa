import { useCallback, useEffect, useState, type FormEvent } from 'react'
import { ApiError, apiRequest } from '../api/client'
import type { ContainerDetail, ContainerSummary, ItemDto } from '../types/api'

const statusLabels = { Fresh: 'Придатний', ExpiringSoon: 'Незабаром', Expired: 'Протермінований' }

export function InventoryPage() {
  const [containers, setContainers] = useState<ContainerSummary[]>([])
  const [selectedId, setSelectedId] = useState('')
  const [detail, setDetail] = useState<ContainerDetail | null>(null)
  const [name, setName] = useState('')
  const [search, setSearch] = useState('')
  const [containerSort, setContainerSort] = useState<'Alphabetical' | 'CriticalFirst' | 'ExpirationDate'>('CriticalFirst')
  const [itemSort, setItemSort] = useState<'CriticalFirst' | 'ExpirationDate' | 'Name'>('CriticalFirst')
  const [itemForm, setItemForm] = useState({ name: '', category: '', expirationDate: '', openedAt: '', periodAfterOpeningDays: '' })
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  const loadContainers = useCallback(async () => {
    const result = await apiRequest<ContainerSummary[]>(`/api/containers?sortOrder=${containerSort}`)
    setContainers(result)
    setSelectedId(current => current && result.some(container => container.id === current) ? current : result[0]?.id ?? '')
  }, [containerSort])

  const loadDetail = useCallback(async () => {
    if (!selectedId) { setDetail(null); return }
    const query = new URLSearchParams({ sortBy: itemSort })
    if (search.trim()) query.set('search', search.trim())
    setDetail(await apiRequest<ContainerDetail>(`/api/containers/${selectedId}?${query}`))
  }, [selectedId, search, itemSort])

  useEffect(() => {
    loadContainers().catch(showError)
  }, [loadContainers])

  useEffect(() => {
    loadDetail().catch(showError)
  }, [loadDetail])

  function showError(caught: unknown) {
    setError(caught instanceof ApiError ? caught.message : 'Не вдалося завантажити дані.')
  }

  async function createContainer(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setBusy(true); setError('')
    try {
      const created = await apiRequest<ContainerSummary>('/api/containers', { method: 'POST', body: JSON.stringify({ name: name.trim(), defaultSortOrder: 'CriticalFirst' }) })
      setName('')
      await loadContainers()
      setSelectedId(created.id)
    } catch (caught) { showError(caught) } finally { setBusy(false) }
  }

  async function addItem(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (!selectedId) return
    setBusy(true); setError('')
    try {
      await apiRequest<ItemDto>(`/api/containers/${selectedId}/items`, {
        method: 'POST',
        body: JSON.stringify({
          name: itemForm.name.trim(), category: itemForm.category.trim(),
          expirationDate: itemForm.expirationDate || null, openedAt: itemForm.openedAt || null,
          periodAfterOpeningDays: itemForm.periodAfterOpeningDays ? Number(itemForm.periodAfterOpeningDays) : null,
        }),
      })
      setItemForm({ name: '', category: '', expirationDate: '', openedAt: '', periodAfterOpeningDays: '' })
      await Promise.all([loadContainers(), loadDetail()])
    } catch (caught) { showError(caught) } finally { setBusy(false) }
  }

  return (
    <div className="page-grid">
      <section className="page-heading">
        <div><span className="eyebrow">Ваші запаси</span><h1>Мої списки</h1><p className="muted">Усе необхідне — під контролем і вчасно.</p></div>
        <div className="heading-stat"><strong>{containers.reduce((total, container) => total + container.totalItemsCount, 0)}</strong><span>товарів загалом</span></div>
      </section>
      {error && <div className="alert alert-error" role="alert">{error}<button className="alert-dismiss" onClick={() => setError('')} aria-label="Закрити">×</button></div>}

      <section className="inventory-layout">
        <aside className="panel container-panel">
          <div className="panel-heading"><div><span className="eyebrow">Колекції</span><h2>Списки</h2></div><span className="count-badge">{containers.length}</span></div>
          <label className="sort-control">Сортувати списки<select value={containerSort} onChange={event => setContainerSort(event.target.value as typeof containerSort)}><option value="CriticalFirst">Критичні спочатку</option><option value="Alphabetical">За назвою</option><option value="ExpirationDate">За терміном</option></select></label>
          <div className="container-list">
            {containers.map(container => <button key={container.id} className={`container-row ${selectedId === container.id ? 'selected' : ''}`} onClick={() => setSelectedId(container.id)}>
              <span className="container-icon">▤</span><span className="container-row-copy"><strong>{container.name}</strong><small>{container.totalItemsCount} товарів</small></span><span className="row-chevron">›</span>
            </button>)}
            {containers.length === 0 && <div className="empty-state compact"><span className="empty-icon">＋</span><strong>Списків ще немає</strong><small>Створіть перший список нижче.</small></div>}
          </div>
          <form className="inline-create" onSubmit={createContainer}><label htmlFor="container-name">Новий список</label><div className="inline-fields"><input id="container-name" placeholder="Наприклад, Домашня аптечка" value={name} onChange={event => setName(event.target.value)} maxLength={120} required /><button className="button button-dark" disabled={busy} aria-label="Створити список">＋</button></div></form>
        </aside>

        <section className="panel detail-panel">
          {detail ? <>
            <div className="detail-heading"><div><span className="eyebrow">Список товарів</span><h2>{detail.name}</h2></div><div className="detail-tools"><label className="search-field"><span aria-hidden="true">⌕</span><input aria-label="Пошук товарів" placeholder="Назва або категорія" value={search} onChange={event => setSearch(event.target.value)} /></label><label className="sort-control sort-inline"><span className="sr-only">Сортувати товари</span><select aria-label="Сортувати товари" value={itemSort} onChange={event => setItemSort(event.target.value as typeof itemSort)}><option value="CriticalFirst">Критичні спочатку</option><option value="ExpirationDate">За терміном</option><option value="Name">За назвою</option></select></label></div></div>
            {(() => { const summary = containers.find(container => container.id === selectedId); return summary ? <div className="status-summary"><span><i className="dot dot-fresh" />{summary.freshCount} придатні</span><span><i className="dot dot-soon" />{summary.expiringSoonCount} незабаром</span><span><i className="dot dot-expired" />{summary.expiredCount} протерміновані</span></div> : null })()}
            <div className="items-list">
              {detail.items.map(item => <ItemRow key={item.id} item={item} />)}
              {detail.items.length === 0 && <div className="empty-state"><span className="empty-icon">⌕</span><strong>{search ? 'Нічого не знайдено' : 'У цьому списку поки порожньо'}</strong><small>{search ? 'Спробуйте інший запит.' : 'Додайте перший товар нижче.'}</small></div>}
            </div>
            <form className="add-item-form" onSubmit={addItem}>
              <div className="form-section-title"><span className="add-symbol">＋</span><div><strong>Додати товар</strong><small>Вкажіть термін придатності або PAO після відкриття.</small></div></div>
              <div className="form-grid">
                <label>Назва<input value={itemForm.name} onChange={event => setItemForm({ ...itemForm, name: event.target.value })} maxLength={200} required /></label>
                <label>Категорія<input placeholder="Догляд, перев’язувальні…" value={itemForm.category} onChange={event => setItemForm({ ...itemForm, category: event.target.value })} maxLength={100} required /></label>
                <label>Термін придатності<input type="date" value={itemForm.expirationDate} onChange={event => setItemForm({ ...itemForm, expirationDate: event.target.value })} /></label>
                <label>Відкрито<input type="date" value={itemForm.openedAt} onChange={event => setItemForm({ ...itemForm, openedAt: event.target.value })} /></label>
                <label>PAO, днів<input type="number" min="1" placeholder="Наприклад, 30" value={itemForm.periodAfterOpeningDays} onChange={event => setItemForm({ ...itemForm, periodAfterOpeningDays: event.target.value })} /></label>
                <div className="form-action"><button className="button button-primary" disabled={busy}>{busy ? 'Зберігаємо…' : 'Додати товар'}<span>→</span></button></div>
              </div>
            </form>
          </> : <div className="empty-state detail-empty"><span className="empty-icon">▤</span><strong>Оберіть або створіть список</strong><small>Ваші товари з’являться тут.</small></div>}
        </section>
      </section>
    </div>
  )
}

function ItemRow({ item }: { item: ItemDto }) {
  return <article className="item-row">
    <span className={`item-indicator status-${item.status.toLowerCase()}`} />
    <div className="item-main"><strong>{item.name}</strong><span>{item.category}</span></div>
    <div className="item-expiry"><small>{item.effectiveExpirationDate ? item.daysRemaining !== null && item.daysRemaining <= 0 ? 'Термін завершився' : 'Завершення' : 'Термін не задано'}</small><strong>{item.effectiveExpirationDate ? item.daysRemaining !== null && item.daysRemaining < 0 ? `${Math.abs(item.daysRemaining)} дн. тому` : item.daysRemaining === 0 ? 'Сьогодні' : new Date(`${item.effectiveExpirationDate}T00:00:00`).toLocaleDateString('uk-UA') : '—'}</strong>{item.daysRemaining !== null && item.daysRemaining > 0 && <small>Залишилось {item.daysRemaining} дн.</small>}</div>
    <span className={`status-pill status-${item.status.toLowerCase()}`}>{statusLabels[item.status]}</span>
    {item.periodAfterOpeningDays && <span className="pao-tag">PAO {item.periodAfterOpeningDays} дн.</span>}
  </article>
}
