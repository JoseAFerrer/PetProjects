import { useEffect, useState } from 'react'
import './App.css'
import './components/comb/hexagon.css'
import Comb from './components/comb/comb'


function App() {
  const [writtenWord, setWrittenWord] = useState("")
  

  function AddLetter(x:string){
    const written = writtenWord+x;
    setWrittenWord(written);
  }


  return (
    <>
      <div>
        <Comb word='norbert' addLetter={AddLetter} />
          <div className="container">
              <button className="hex pos0" onClick={() => AddLetter("A")}>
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
      <div className="card">
          <button onClick={() => setWrittenWord((writtenWord) => writtenWord + "Ab")}>
              written word is {writtenWord}
          </button>
      </div>
    </>
  )
}

export default App
