import Hexagon from "./hexagon";

interface CombProps {
    word: string
    addLetter: (x: string) => void
}


function Comb ( props: CombProps){
    const letters = props.word.split('')

    return <div>
        <Hexagon 
            className="hex pos1"
            letter={letters[0]} 
            addLetter={() => props.addLetter(letters[0])} >
        </Hexagon>
        <Hexagon 
            className="hex pos4"
            letter={letters[1]} 
            addLetter={() => props.addLetter(letters[1])} >
        </Hexagon>
        {/* <Hexagon letter={props.word} ></Hexagon>
        <Hexagon letter={props.word} ></Hexagon>
        <Hexagon letter={props.word} ></Hexagon>
        <Hexagon letter={props.word} ></Hexagon>
        <Hexagon letter={props.word} ></Hexagon>
        <Hexagon letter={props.word} ></Hexagon> */}
    </div>
}

export default Comb;