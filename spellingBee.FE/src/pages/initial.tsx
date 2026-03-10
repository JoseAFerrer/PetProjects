import { useState } from "react";
import Comb from "../components/comb/comb";
import HardCodedHexs from "../components/hardCodedHexs";
import CombButtons from "../components/comb/combButtons";
import WordList from "../components/scores/wordList";
import PrettyScore from "../components/scores/prettyScore";
import InitialHeader from "../components/initialHeader";
import Footer from "../components/footer";

function InitialPage() {
  const [writtenWord, setWrittenWord] = useState("");

  function AddLetter(x: string) {
    const written = writtenWord + x;
    setWrittenWord(written);
  }

  return (
    <div>
      <InitialHeader></InitialHeader>
      <h1 className="card">Word: {writtenWord}</h1>
      <Comb word="zopirte" addLetter={AddLetter} />
      <CombButtons></CombButtons>
      <WordList></WordList>
      <PrettyScore></PrettyScore>
      <HardCodedHexs addLetter={AddLetter}></HardCodedHexs>
      <Footer></Footer>
    </div>
  );
}

export default InitialPage;
