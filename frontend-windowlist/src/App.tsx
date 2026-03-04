import { useWindows } from './hooks/useWindows';

export default function App() {
  const { windows, loading, error, refresh, recentlyAdded, isLive } = useWindows();

  return (
    <div style={styles.container}>
      <div style={styles.header}>
        <div>
          <h1 style={styles.heading}>
            Window List
            {isLive && <span style={styles.liveBadge}>LIVE</span>}
          </h1>
          <p style={styles.subtitle}>WebView2 + React IPC Demo &mdash; Win32 P/Invoke</p>
        </div>
        <button onClick={refresh} style={styles.refreshBtn} disabled={loading}>
          {loading ? 'Refreshing...' : 'Refresh'}
        </button>
      </div>

      {error && <p style={styles.error}>{error}</p>}

      <div style={styles.tableWrapper}>
        <table style={styles.table}>
          <thead>
            <tr>
              <th style={{ ...styles.th, width: '40%' }}>Title</th>
              <th style={{ ...styles.th, width: '20%' }}>Process</th>
              <th style={{ ...styles.th, width: '25%' }}>Class</th>
              <th style={{ ...styles.th, width: '15%', textAlign: 'right' }}>PID</th>
            </tr>
          </thead>
          <tbody>
            {windows.map((w) => (
              <tr key={w.handle} style={recentlyAdded.has(w.handle) ? { ...styles.row, ...styles.addedRow } : styles.row}>
                <td style={styles.titleCell}>{w.title}</td>
                <td style={styles.monoCell}>{w.processName}</td>
                <td style={styles.monoCell}>{w.className}</td>
                <td style={styles.pidCell}>{w.processId}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {!loading && windows.length === 0 && !error && (
        <p style={styles.empty}>No windows found.</p>
      )}

      {!loading && windows.length > 0 && (
        <p style={styles.count}>{windows.length} windows</p>
      )}
    </div>
  );
}

const styles: Record<string, React.CSSProperties> = {
  container: {
    maxWidth: 800,
    margin: '40px auto',
    padding: '0 20px',
    fontFamily: '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif',
  },
  header: {
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'flex-start',
    marginBottom: 20,
  },
  heading: {
    fontSize: 28,
    fontWeight: 700,
    margin: 0,
    color: '#1a1a2e',
  },
  subtitle: {
    fontSize: 13,
    color: '#888',
    margin: '4px 0 0',
  },
  refreshBtn: {
    padding: '10px 20px',
    fontSize: 15,
    fontWeight: 600,
    background: '#4361ee',
    color: '#fff',
    border: 'none',
    borderRadius: 8,
    cursor: 'pointer',
    marginTop: 4,
  },
  error: {
    color: '#e74c3c',
    fontSize: 14,
    margin: '0 0 12px',
  },
  tableWrapper: {
    overflowX: 'auto',
  },
  table: {
    width: '100%',
    borderCollapse: 'collapse',
    fontSize: 14,
  },
  th: {
    textAlign: 'left',
    padding: '10px 12px',
    borderBottom: '2px solid #e0e0e0',
    color: '#555',
    fontWeight: 600,
    fontSize: 13,
    textTransform: 'uppercase' as const,
    letterSpacing: '0.5px',
  },
  row: {
    borderBottom: '1px solid #f0f0f0',
  },
  titleCell: {
    padding: '8px 12px',
    overflow: 'hidden',
    textOverflow: 'ellipsis',
    whiteSpace: 'nowrap',
    maxWidth: 0,
    color: '#1a1a2e',
  },
  monoCell: {
    padding: '8px 12px',
    fontFamily: '"Cascadia Code", "Fira Code", "Consolas", monospace',
    fontSize: 13,
    color: '#555',
  },
  pidCell: {
    padding: '8px 12px',
    textAlign: 'right',
    fontFamily: '"Cascadia Code", "Fira Code", "Consolas", monospace',
    fontSize: 13,
    color: '#555',
  },
  empty: {
    textAlign: 'center',
    color: '#888',
    fontSize: 14,
    marginTop: 20,
  },
  count: {
    textAlign: 'right',
    color: '#aaa',
    fontSize: 12,
    marginTop: 8,
  },
  liveBadge: {
    display: 'inline-block',
    marginLeft: 10,
    padding: '2px 8px',
    fontSize: 11,
    fontWeight: 700,
    color: '#fff',
    backgroundColor: '#e74c3c',
    borderRadius: 4,
    verticalAlign: 'middle',
    letterSpacing: '0.5px',
    textTransform: 'uppercase' as const,
  },
  addedRow: {
    backgroundColor: 'rgba(39, 174, 96, 0.1)',
  },
};
