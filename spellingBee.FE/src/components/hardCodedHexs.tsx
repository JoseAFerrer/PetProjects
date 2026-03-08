import "./comb/hexagon.css";

interface HardCodedProps{
    addLetter: (x:string) => void
}

function HardCodedHexs(props: HardCodedProps) {
  return (
      <div className="container">
        <button className="hex pos0" onClick={() => props.addLetter("A")}>
          letter a
        </button>
        <button className="hex pos1" onClick={() => props.addLetter("b")}>
          letter b
        </button>
        <button className="hex pos2" onClick={() => props.addLetter("c")}>
          letter c
        </button>
        <button className="hex pos3" onClick={() => props.addLetter("d")}>
          main (d)
        </button>
        <button className="hex pos4" onClick={() => props.addLetter("e")}>
          letter e
        </button>
        <button className="hex pos5" onClick={() => props.addLetter("f")}>
          letter f
        </button>
        <button className="hex pos6" onClick={() => props.addLetter("g")}>
          letter g
        </button>
      </div>
  );
}


export default HardCodedHexs;