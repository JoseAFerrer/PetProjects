import Hexagon from "./hexagon";

interface CombProps {
    word: string
    addLetter: (x: string) => void
}


function Comb ( props: CombProps){
    var letters = props.word.split('')

    return <div>
        <Hexagon letter={letters[0]} addLetter={props.addLetter} ></Hexagon>
        {/* <Hexagon letter={props.word} ></Hexagon>
        <Hexagon letter={props.word} ></Hexagon>
        <Hexagon letter={props.word} ></Hexagon>
        <Hexagon letter={props.word} ></Hexagon>
        <Hexagon letter={props.word} ></Hexagon>
        <Hexagon letter={props.word} ></Hexagon> */}
    </div>
}

export default Comb;