import { useState } from 'react';
import { useTodos } from './hooks/useTodos';

export default function App() {
  const { todos, loading, error, add, toggle, remove } = useTodos();
  const [newTitle, setNewTitle] = useState('');

  const handleAdd = async (e: React.FormEvent) => {
    e.preventDefault();
    const title = newTitle.trim();
    if (!title) return;
    await add(title);
    setNewTitle('');
  };

  return (
    <div style={styles.container}>
      <h1 style={styles.heading}>Todo App</h1>
      <p style={styles.subtitle}>WebView2 + React IPC Demo</p>

      <form onSubmit={handleAdd} style={styles.form}>
        <input
          type="text"
          value={newTitle}
          onChange={(e) => setNewTitle(e.target.value)}
          placeholder="What needs to be done?"
          style={styles.input}
          autoFocus
        />
        <button type="submit" style={styles.addBtn} disabled={!newTitle.trim()}>
          Add
        </button>
      </form>

      {loading && <p style={styles.status}>Loading...</p>}
      {error && <p style={{ ...styles.status, color: '#e74c3c' }}>{error}</p>}

      <ul style={styles.list}>
        {todos.map((todo) => (
          <li key={todo.id} style={styles.item}>
            <label style={styles.label}>
              <input
                type="checkbox"
                checked={todo.completed}
                onChange={() => toggle(todo)}
                style={styles.checkbox}
              />
              <span style={todo.completed ? styles.completedText : styles.text}>
                {todo.title}
              </span>
            </label>
            <button onClick={() => remove(todo.id)} style={styles.deleteBtn} title="Delete">
              &#215;
            </button>
          </li>
        ))}
      </ul>

      {!loading && todos.length === 0 && (
        <p style={styles.status}>No todos yet. Add one above!</p>
      )}
    </div>
  );
}

const styles: Record<string, React.CSSProperties> = {
  container: {
    maxWidth: 520,
    margin: '40px auto',
    padding: '0 20px',
    fontFamily: '-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif',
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
    margin: '4px 0 24px',
  },
  form: {
    display: 'flex',
    gap: 8,
    marginBottom: 20,
  },
  input: {
    flex: 1,
    padding: '10px 14px',
    fontSize: 15,
    border: '2px solid #e0e0e0',
    borderRadius: 8,
    outline: 'none',
  },
  addBtn: {
    padding: '10px 20px',
    fontSize: 15,
    fontWeight: 600,
    background: '#4361ee',
    color: '#fff',
    border: 'none',
    borderRadius: 8,
    cursor: 'pointer',
  },
  list: {
    listStyle: 'none',
    padding: 0,
    margin: 0,
  },
  item: {
    display: 'flex',
    alignItems: 'center',
    justifyContent: 'space-between',
    padding: '10px 12px',
    borderBottom: '1px solid #f0f0f0',
  },
  label: {
    display: 'flex',
    alignItems: 'center',
    gap: 10,
    flex: 1,
    cursor: 'pointer',
  },
  checkbox: {
    width: 18,
    height: 18,
    cursor: 'pointer',
    accentColor: '#4361ee',
  },
  text: {
    fontSize: 15,
    color: '#1a1a2e',
  },
  completedText: {
    fontSize: 15,
    color: '#aaa',
    textDecoration: 'line-through',
  },
  deleteBtn: {
    background: 'none',
    border: 'none',
    fontSize: 22,
    color: '#ccc',
    cursor: 'pointer',
    padding: '0 4px',
    lineHeight: 1,
  },
  status: {
    textAlign: 'center' as const,
    color: '#888',
    fontSize: 14,
    marginTop: 20,
  },
};
