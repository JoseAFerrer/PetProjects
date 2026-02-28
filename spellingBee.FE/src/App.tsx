import { useState } from 'react'
import reactLogo from './assets/react.svg'
import viteLogo from '/vite.svg'
import './App.css'
import Hexagon from 'react-hexagon'


function App() {
  const [writtenWord, setWrittenWord] = useState("")
    
  return (
    <>
      <div>
          <Hexagon     style={{stroke: '#42873f'}}
          ></Hexagon>
          <div className="container">
              <button className="hex pos0" onClick={() => setWrittenWord((writtenWord) => writtenWord + "A")}>
                  letter 1
              </button>
              <button className="hex pos1" onClick={() => setWrittenWord((writtenWord) => writtenWord + "b")}>
                  letter 2
              </button>
              <button className="hex pos2" onClick={() => setWrittenWord((writtenWord) => writtenWord + "c")}>
                  letter 3
              </button>
              <button className="hex pos3" onClick={() => setWrittenWord((writtenWord) => writtenWord + "d")}>
                  main letter
              </button>
              <button className="hex pos4" onClick={() => setWrittenWord((writtenWord) => writtenWord + "b")}>
                  letter 4
              </button>
              <button className="hex pos5" onClick={() => setWrittenWord((writtenWord) => writtenWord + "c")}>
                  letter 5
              </button>
              <button className="hex pos6" onClick={() => setWrittenWord((writtenWord) => writtenWord + "d")}>
                  letter 6
              </button>
          </div>
      </div>
      <h1>Vite + React</h1>
      <div className="card">
          <button onClick={() => setWrittenWord((writtenWord) => writtenWord + "Ab")}>
              written word is {writtenWord}
          </button>
        <p>
          Edit <code>src/App.tsx</code> and save to test HMR
        </p>
      </div>
      <p className="read-the-docs">
        Click on the Vite and React logos to learn more
      </p>
    </>
  )
}

export default App
