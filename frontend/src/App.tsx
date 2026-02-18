import './App.css'

function App() {

  return (
    <>
      <div>
        <p>Hit the health check endpoint.</p>
        <button onClick={async () => {
          fetch("/api").then(a => a.text()).then(a => console.log(a))
        }}>Hit default endpoint</button>
        <button onClick={async () => {
          fetch("/api/ids").then(a => a.json()).then(a => console.log(a))
        }}>Get IDS</button>
      </div>
    </>
  )
}

export default App
