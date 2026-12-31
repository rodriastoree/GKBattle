import { useEffect, useRef, useState } from 'react'
import { getHealth } from './services/health'
import './App.css'

type BackendState =
  | { kind: 'checking' }
  | { kind: 'connected' }
  | { kind: 'error'; message: string }

function App() {
  const [backend, setBackend] = useState<BackendState>({ kind: 'checking' })
  const request = useRef<AbortController | null>(null)
  const requestId = useRef(0)

  const runCheck = async () => {
    request.current?.abort()
    const controller = new AbortController()
    const currentId = ++requestId.current
    request.current = controller
    try {
      await getHealth(controller.signal)
      if (!controller.signal.aborted && currentId === requestId.current) {
        setBackend({ kind: 'connected' })
      }
    } catch (error) {
      if (!controller.signal.aborted && currentId === requestId.current) {
        setBackend({
          kind: 'error',
          message: error instanceof Error ? error.message : 'No se pudo consultar la API.',
        })
      }
    } finally {
      if (request.current === controller) {
        request.current = null
      }
    }
  }

  useEffect(() => {
    const controller = new AbortController()
    const currentId = ++requestId.current
    request.current = controller

    void getHealth(controller.signal).then(
      () => {
        if (!controller.signal.aborted && currentId === requestId.current) {
          setBackend({ kind: 'connected' })
        }
      },
      (error: unknown) => {
        if (!controller.signal.aborted && currentId === requestId.current) {
          setBackend({
            kind: 'error',
            message: error instanceof Error ? error.message : 'No se pudo consultar la API.',
          })
        }
      },
    ).finally(() => {
      if (request.current === controller) {
        request.current = null
      }
    })

    return () => {
      requestId.current += 1
      controller.abort()
    }
  }, [])

  const retry = () => {
    setBackend({ kind: 'checking' })
    void runCheck()
  }

  return (
    <main className="page">
      <section className="intro" aria-labelledby="page-title">
        <p className="eyebrow">Aplicación web</p>
        <h1 id="page-title">GKBattle</h1>
        <p className="description">Plataforma de gestión de batallas de arqueros.</p>
        <p className="status">Estado provisional de integración de componentes.</p>

        <section className="components" aria-labelledby="components-title">
          <h2 id="components-title">Estado de componentes</h2>
          <dl className="component-list">
            <div className="component">
              <dt>Frontend</dt>
              <dd>Operativo</dd>
            </div>
            <div className="component">
              <dt>Backend</dt>
              <dd role="status" aria-live="polite">
                {backend.kind === 'checking' && 'Consultando…'}
                {backend.kind === 'connected' && 'Conectado'}
                {backend.kind === 'error' && 'No disponible'}
              </dd>
            </div>
            <div className="component">
              <dt>Base de datos</dt>
              <dd>Sin configurar</dd>
            </div>
          </dl>
          {backend.kind === 'error' && <p className="error" role="alert">{backend.message}</p>}
          <button type="button" onClick={retry} disabled={backend.kind === 'checking'}>
            Reintentar conexión
          </button>
        </section>
      </section>
    </main>
  )
}

export default App
