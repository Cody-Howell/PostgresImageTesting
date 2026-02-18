import './App.css'

function App() {

  return (
    <>
      <div>
        <p>Hit the health check endpoint.</p>
        <button onClick={async () => {
          fetch("/api").then(a => a.text()).then(a => console.log(a))
        }}>Hit default endpoint</button>
      </div>
    </>
  )
}

export default App
