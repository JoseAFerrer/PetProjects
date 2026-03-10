import Hexagon from "./hexagon";
import styles from "./comb.module.css";

interface CombProps {
  word: string;
  addLetter: (x: string) => void;
}

function Comb(props: CombProps) {
  const letters = props.word.split("");

  return (
    <div className={styles.Comb}>
      <Hexagon
        className="hex pos0"
        letter={letters[0]}
        addLetter={() => props.addLetter(letters[0])}
      ></Hexagon>
      <Hexagon
        className="hex pos1"
        letter={letters[1]}
        addLetter={() => props.addLetter(letters[1])}
      ></Hexagon>
      <Hexagon
        className="hex pos2"
        letter={letters[2]}
        addLetter={() => props.addLetter(letters[2])}
      ></Hexagon>
      <Hexagon
        className="hex pos3"
        letter={letters[3]}
        addLetter={() => props.addLetter(letters[3])}
      ></Hexagon>
      <Hexagon
        className="hex pos4"
        letter={letters[4]}
        addLetter={() => props.addLetter(letters[4])}
      ></Hexagon>
      <Hexagon
        className="hex pos5"
        letter={letters[5]}
        addLetter={() => props.addLetter(letters[5])}
      ></Hexagon>
      <Hexagon
        className="hex pos6"
        letter={letters[6]}
        addLetter={() => props.addLetter(letters[6])}
      ></Hexagon>
    </div>
  );
}

export default Comb;
