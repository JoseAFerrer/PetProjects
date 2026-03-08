import { useState } from "react";
import "./App.css";
import "./components/comb/hexagon.css";
import Comb from "./components/comb/comb";
import HardCodedHexs from "./components/hardCodedHexs";

function App() {
  const [writtenWord, setWrittenWord] = useState("");

  function AddLetter(x: string) {
    const written = writtenWord + x;
    setWrittenWord(written);
  }

  return (
    <div>
      <Comb word="zopirte" addLetter={AddLetter} />
      <div className="card">
        <button
          onClick={() => setWrittenWord((writtenWord) => writtenWord + "Ab")}
        >
          Written word is {writtenWord}
        </button>
        <HardCodedHexs addLetter={AddLetter}></HardCodedHexs>
      </div>
    </div>
  );
}

export default App;
