
interface HexagonProps{
    className: string
    letter: string
    addLetter: () => void
}


function Hexagon (props: HexagonProps){
    return (
        <button
        className={props.className} 
        onClick={() => props.addLetter()}>
        {props.letter}
    </button>
    )
}

export default Hexagon