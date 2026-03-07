
interface HexagonProps{
    letter: string
    addLetter: (x:string) => void
}


function Hexagon (props: HexagonProps){
    return (
        <button
        className="hex pos1" 
        onClick={() => props.addLetter(props.letter)}>
        {props.letter}
    </button>
    )
}

export default Hexagon