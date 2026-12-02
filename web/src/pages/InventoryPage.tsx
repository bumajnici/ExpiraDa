import { useCallback, useEffect, useRef, useState, type FormEvent, type ReactNode } from 'react'
import { ApiError, apiRequest, getUserErrorMessage } from '../api/client'
import type { ContainerDetail, ContainerSummary, ItemDto } from '../types/api'

type ItemSort = 'CriticalFirst' | 'ExpirationDate' | 'Name'
type ContainerForm = { name: string }
type ItemForm = { name: string; category: string; expirationDate: string; openedAt: string; periodAfterOpeningDays: string }

const itemSortOptions: { value: ItemSort; label: string }[] = [
  { value: 'CriticalFirst', label: 'Критичні спочатку' },
  { value: 'ExpirationDate', label: 'За терміном придатності' },
  { value: 'Name', label: 'За назвою' },
]
const statusLabels = { Fresh: 'Придатний', ExpiringSoon: 'Незабаром', Expired: 'Протермінований' }
const emptyItem: ItemForm = { name: '', category: '', expirationDate: '', openedAt: '', periodAfterOpeningDays: '' }

export function InventoryPage({ listId, onNavigateToList, onEmailVerificationRequired }: { listId: string | null; onNavigateToList: (id: string | null) => void; onEmailVerificationRequired: () => void }) {
  const [containers, setContainers] = useState<ContainerSummary[]>([])
  const [targetContainerId, setTargetContainerId] = useState('')
  const [detail, setDetail] = useState<ContainerDetail | null>(null)
  const [notFound, setNotFound] = useState(false)
  const [itemSort, setItemSort] = useState<ItemSort>('CriticalFirst')
  const [search, setSearch] = useState('')
  const [containerForm, setContainerForm] = useState<ContainerForm>({ name: '' })
  const [itemForm, setItemForm] = useState<ItemForm>(emptyItem)
  const [modal, setModal] = useState<'create-container' | 'edit-container' | 'delete-container' | 'add-item' | 'edit-item' | 'delete-item' | null>(null)
  const [targetItem, setTargetItem] = useState<ItemDto | null>(null)
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  const loadContainers = useCallback(async () => {
    const result = await apiRequest<ContainerSummary[]>('/api/containers?sortOrder=Alphabetical')
    setContainers(result)
  }, [])

  const loadDetail = useCallback(async () => {
    if (!listId) { setDetail(null); setNotFound(false); return }
    setDetail(null)
    setNotFound(false)
    const query = new URLSearchParams({ sortBy: itemSort })
    if (search.trim()) query.set('search', search.trim())
    setDetail(await apiRequest<ContainerDetail>(`/api/containers/${listId}?${query}`))
  }, [listId, itemSort, search])

  useEffect(() => { loadContainers().catch(showError) }, [loadContainers])
  useEffect(() => { loadDetail().catch(showError) }, [loadDetail])

  function showError(caught: unknown) {
    if (listId && caught instanceof ApiError && caught.status === 404) {
      setNotFound(true)
      setError('Список не знайдено або у вас немає до нього доступу.')
      return
    }
    if (caught instanceof ApiError && caught.code === 'email_not_verified') onEmailVerificationRequired()
    setError(getUserErrorMessage(caught, 'Не вдалося завантажити дані. Перевірте з’єднання та спробуйте ще раз.'))
  }

  function openCreateContainer() {
    setTargetContainerId('')
    setContainerForm({ name: '' })
    setModal('create-container')
  }

  function openEditContainer(container: ContainerSummary) {
    setContainerForm({ name: container.name })
    setTargetContainerId(container.id)
    setModal('edit-container')
  }

  async function saveContainer(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setBusy(true); setError('')
    try {
      if (modal === 'create-container') {
        const created = await apiRequest<ContainerSummary>('/api/containers', { method: 'POST', body: JSON.stringify({ ...containerForm, defaultSortOrder: 'CriticalFirst' }) })
        await loadContainers()
        onNavigateToList(created.id)
      } else {
        await apiRequest<ContainerSummary>(`/api/containers/${targetContainerId}`, { method: 'PUT', body: JSON.stringify({ ...containerForm, defaultSortOrder: null }) })
        await loadContainers()
        await loadDetail()
      }
      setModal(null)
    } catch (caught) { showError(caught) } finally { setBusy(false) }
  }

  async function deleteContainer() {
    setBusy(true); setError('')
    try {
      await apiRequest<void>(`/api/containers/${targetContainerId}`, { method: 'DELETE' })
      setModal(null)
      if (listId === targetContainerId) onNavigateToList(null)
      setDetail(null)
      await loadContainers()
    } catch (caught) { showError(caught) } finally { setBusy(false) }
  }

  function openAddItem() {
    setItemForm(emptyItem); setTargetItem(null); setModal('add-item')
  }

  function openEditItem(item: ItemDto) {
    setTargetItem(item)
    setItemForm({ name: item.name, category: item.category, expirationDate: item.expirationDate ?? '', openedAt: item.openedAt ?? '', periodAfterOpeningDays: item.periodAfterOpeningDays?.toString() ?? '' })
    setModal('edit-item')
  }

  async function saveItem(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (!listId) return
    setBusy(true); setError('')
    const payload = {
      name: itemForm.name.trim(), category: itemForm.category.trim(),
      expirationDate: itemForm.expirationDate || null, openedAt: itemForm.openedAt || null,
      periodAfterOpeningDays: itemForm.periodAfterOpeningDays ? Number(itemForm.periodAfterOpeningDays) : null,
    }
    try {
      if (modal === 'edit-item' && targetItem) {
        await apiRequest<ItemDto>(`/api/items/${targetItem.id}`, { method: 'PUT', body: JSON.stringify(payload) })
      } else {
        await apiRequest<ItemDto>(`/api/containers/${listId}/items`, { method: 'POST', body: JSON.stringify(payload) })
      }
      setModal(null)
      await Promise.all([loadContainers(), loadDetail()])
    } catch (caught) { showError(caught) } finally { setBusy(false) }
  }

  async function deleteItem() {
    if (!targetItem) return
    setBusy(true); setError('')
    try {
      await apiRequest<void>(`/api/items/${targetItem.id}`, { method: 'DELETE' })
      setModal(null); setTargetItem(null)
      await Promise.all([loadContainers(), loadDetail()])
    } catch (caught) { showError(caught) } finally { setBusy(false) }
  }

  const activeContainer = containers.find(container => container.id === listId)

  return <div className="page-grid inventory-page">
    {error && <div className="alert alert-error" role="alert">{error}<button className="alert-dismiss" onClick={() => setError('')} aria-label="Закрити">×</button></div>}
    {!listId ? <>
      <section className="page-heading"><div><span className="eyebrow">Ваші запаси</span><h1>Мої списки</h1><p className="muted">Усе необхідне — під контролем і вчасно.</p></div><div className="heading-stat"><strong>{containers.reduce((total, container) => total + container.totalItemsCount, 0)}</strong><span>товарів загалом</span></div></section>
      <div className="inventory-toolbar"><span className="inventory-count">{containers.length} {containers.length === 1 ? 'список' : 'списки'}</span></div>
      <section className="container-grid" aria-label="Списки товарів">
        {containers.map(container => <article className="container-card" key={container.id}>
          <button className="container-card-open" onClick={() => { setSearch(''); onNavigateToList(container.id) }} aria-label={`Відкрити список ${container.name}`}>
            <span className="container-card-icon">▤</span><h2>{container.name}</h2><span className="container-card-total">{container.totalItemsCount} товарів</span>
            <span className="container-card-statuses"><span className="status-count fresh"><i />{container.freshCount}</span><span className="status-count soon"><i />{container.expiringSoonCount}</span><span className="status-count expired"><i />{container.expiredCount}</span></span>
            <span className={`container-card-worst status-${container.worstStatus.toLowerCase()}`}>{statusLabels[container.worstStatus]}</span>
          </button>
          <CardActionMenu label={`списку ${container.name}`} onEdit={() => openEditContainer(container)} onDelete={() => { setTargetContainerId(container.id); setModal('delete-container') }} />
        </article>)}
        <button className="container-add-card" onClick={openCreateContainer}><span>＋</span><strong>Новий список</strong></button>
        {containers.length === 0 && <div className="inventory-empty"><span className="empty-icon">▤</span><strong>Почніть зі свого першого списку</strong><small>Створіть список для аптечки, догляду або продуктів.</small></div>}
      </section>
    </> : <>
      <section className="detail-page-heading"><button className="back-button" onClick={() => onNavigateToList(null)}>← Усі списки</button><div className="detail-page-title"><span className="eyebrow">Вміст списку</span><h1>{detail?.name ?? activeContainer?.name ?? (notFound ? 'Список недоступний' : 'Завантаження…')}</h1></div><div className="detail-page-actions">{activeContainer && <button className="button button-quiet" onClick={() => openEditContainer(activeContainer)}>Налаштувати список</button>}{!notFound && <button className="button button-primary" onClick={openAddItem}><span>＋</span> Додати товар</button>}</div></section>
      {notFound ? <section className="panel unavailable-list"><span className="empty-icon">?</span><h2>Не вдалося відкрити цей список</h2><p>Можливо, його видалено або він належить іншому користувачу.</p><button className="button button-primary" onClick={() => { setError(''); onNavigateToList(null) }}>Повернутися до всіх списків</button></section> : <>
      {activeContainer && <div className="status-summary detail-status-summary"><span><i className="dot dot-fresh" />{activeContainer.freshCount} придатні</span><span><i className="dot dot-soon" />{activeContainer.expiringSoonCount} незабаром</span><span><i className="dot dot-expired" />{activeContainer.expiredCount} протерміновані</span></div>}
      <section className="panel detail-panel inventory-detail-panel">
        <div className="detail-toolbar"><label className="search-field"><span aria-hidden="true">⌕</span><input aria-label="Пошук товарів" placeholder="Назва або категорія" value={search} onChange={event => setSearch(event.target.value)} /></label><label className="sort-control"><span>Сортування</span><select value={itemSort} onChange={event => setItemSort(event.target.value as ItemSort)}>{itemSortOptions.map(option => <option key={option.value} value={option.value}>{option.label}</option>)}</select></label><span className="detail-item-count">{detail?.items.length ?? 0} товарів</span></div>
        <div className="items-list">{detail?.items.map(item => <ItemRow key={item.id} item={item} onEdit={() => openEditItem(item)} onDelete={() => { setTargetItem(item); setModal('delete-item') }} />)}
          {detail && detail.items.length === 0 && <div className="empty-state"><span className="empty-icon">⌕</span><strong>{search ? 'Нічого не знайдено' : 'У цьому списку поки порожньо'}</strong><small>{search ? 'Спробуйте інший запит.' : 'Додайте перший товар до списку.'}</small></div>}
          {!detail && <div className="skeleton-block" />}
          <button className="item-add-card" onClick={openAddItem}><span>＋</span><strong>Додати товар</strong></button>
        </div>
      </section>
      </>}
    </>}

    {modal === 'create-container' || modal === 'edit-container' ? <Modal title={modal === 'create-container' ? 'Створити список' : 'Налаштувати список'} onClose={() => setModal(null)}>
      <form className="modal-form" onSubmit={saveContainer}><label>Назва списку<input autoFocus value={containerForm.name} onChange={event => setContainerForm({ name: event.target.value })} maxLength={120} placeholder="Наприклад, Домашня аптечка" required /></label><div className="modal-actions"><button type="button" className="button button-quiet" onClick={() => setModal(null)}>Скасувати</button><button className="button button-primary" disabled={busy}>{busy ? 'Зберігаємо…' : 'Зберегти'}</button></div></form>
    </Modal> : null}
    {modal === 'delete-container' ? <Modal title="Видалити список?" onClose={() => setModal(null)}><p className="modal-message">Список «{containers.find(container => container.id === targetContainerId)?.name}» і всі його товари буде видалено.</p><div className="modal-actions"><button className="button button-quiet" onClick={() => setModal(null)}>Скасувати</button><button className="button button-danger" disabled={busy} onClick={deleteContainer}>{busy ? 'Видаляємо…' : 'Видалити список'}</button></div></Modal> : null}
    {modal === 'add-item' || modal === 'edit-item' ? <Modal title={modal === 'add-item' ? 'Додати товар' : 'Редагувати товар'} onClose={() => setModal(null)}><form className="modal-form" onSubmit={saveItem}><label>Назва товару<input autoFocus value={itemForm.name} onChange={event => setItemForm({ ...itemForm, name: event.target.value })} maxLength={200} required /></label><label>Категорія<input placeholder="Догляд, перев’язувальні…" value={itemForm.category} onChange={event => setItemForm({ ...itemForm, category: event.target.value })} maxLength={100} required /></label><div className="modal-form-grid"><label>Термін придатності<input type="date" value={itemForm.expirationDate} onChange={event => setItemForm({ ...itemForm, expirationDate: event.target.value })} /></label><label>Дата відкриття<input type="date" value={itemForm.openedAt} onChange={event => setItemForm({ ...itemForm, openedAt: event.target.value })} /></label></div><label>PAO після відкриття, днів<input type="number" min="1" placeholder="Наприклад, 30" value={itemForm.periodAfterOpeningDays} onChange={event => setItemForm({ ...itemForm, periodAfterOpeningDays: event.target.value })} /></label><div className="modal-actions"><button type="button" className="button button-quiet" onClick={() => setModal(null)}>Скасувати</button><button className="button button-primary" disabled={busy}>{busy ? 'Зберігаємо…' : modal === 'add-item' ? 'Додати товар' : 'Зберегти зміни'}</button></div></form></Modal> : null}
    {modal === 'delete-item' ? <Modal title="Видалити товар?" onClose={() => setModal(null)}><p className="modal-message">Товар «{targetItem?.name}» буде видалено зі списку.</p><div className="modal-actions"><button className="button button-quiet" onClick={() => setModal(null)}>Скасувати</button><button className="button button-danger" disabled={busy} onClick={deleteItem}>{busy ? 'Видаляємо…' : 'Видалити товар'}</button></div></Modal> : null}
  </div>
}

function ItemRow({ item, onEdit, onDelete }: { item: ItemDto; onEdit: () => void; onDelete: () => void }) {
  return <article className="item-row"><CardActionMenu label={`товару ${item.name}`} onEdit={onEdit} onDelete={onDelete} /><span className={`item-indicator status-${item.status.toLowerCase()}`} /><div className="item-main"><strong>{item.name}</strong><span>{item.category}</span></div><div className="item-expiry"><small>{item.effectiveExpirationDate ? item.daysRemaining !== null && item.daysRemaining <= 0 ? 'Термін завершився' : 'Завершення' : 'Термін не задано'}</small><strong>{item.effectiveExpirationDate ? item.daysRemaining !== null && item.daysRemaining < 0 ? `${Math.abs(item.daysRemaining)} дн. тому` : item.daysRemaining === 0 ? 'Сьогодні' : new Date(`${item.effectiveExpirationDate}T00:00:00`).toLocaleDateString('uk-UA') : '—'}</strong>{item.daysRemaining !== null && item.daysRemaining > 0 && <small>Залишилось {item.daysRemaining} дн.</small>}</div><span className={`status-pill status-${item.status.toLowerCase()}`}>{statusLabels[item.status]}</span>{item.periodAfterOpeningDays && <span className="pao-tag">PAO {item.periodAfterOpeningDays} дн.</span>}</article>
}

function CardActionMenu({ label, onEdit, onDelete }: { label: string; onEdit: () => void; onDelete: () => void }) {
  const menuRef = useRef<HTMLDetailsElement>(null)
  useEffect(() => {
    function closeOutside(event: MouseEvent) {
      if (!menuRef.current?.contains(event.target as Node)) menuRef.current?.removeAttribute('open')
    }
    function closeOnEscape(event: KeyboardEvent) {
      if (event.key === 'Escape') menuRef.current?.removeAttribute('open')
    }
    document.addEventListener('mousedown', closeOutside)
    document.addEventListener('keydown', closeOnEscape)
    return () => {
      document.removeEventListener('mousedown', closeOutside)
      document.removeEventListener('keydown', closeOnEscape)
    }
  }, [])
  function run(action: () => void) {
    menuRef.current?.removeAttribute('open')
    action()
  }
  return <details className="card-action-menu" ref={menuRef}>
    <summary aria-label={`Дії для ${label}`} title="Дії">⋮</summary>
    <div className="card-action-popup" role="menu"><button role="menuitem" onClick={() => run(onEdit)}>Редагувати</button><button role="menuitem" className="delete-action" onClick={() => run(onDelete)}>Видалити</button></div>
  </details>
}

function Modal({ title, onClose, children }: { title: string; onClose: () => void; children: ReactNode }) {
  return <div className="modal-backdrop" role="presentation" onMouseDown={event => { if (event.target === event.currentTarget) onClose() }}><section className="modal-card" role="dialog" aria-modal="true" aria-label={title}><header className="modal-header"><h2>{title}</h2><button className="modal-close" onClick={onClose} aria-label="Закрити">×</button></header>{children}</section></div>
}
