import React from "react";
import "@/styles/worksheet.css";

interface CorrectLetterRow {
  rowNumber: number;
  correctLetter: string;
  incorrectLetter: string;
  incorrectStyle: string;
  showLetterHint?: boolean;
}

interface CorrectIncorrectlyWrittenLettersData {
  renderKey?: string;
  questionType?: string;
  levelId?: number;
  difficultyId?: number;
  letters?: string[];
  rows?: CorrectLetterRow[];
  showLetterHint?: boolean;
  instruction?: string;
}

interface CorrectIncorrectlyWrittenLettersProps {
  data: CorrectIncorrectlyWrittenLettersData;
}

function getCILStyle(style: string): string {
  switch (style) {
    case "ROTATE_LEFT":
      return "cil-rotate-left";

    case "ROTATE_RIGHT":
      return "cil-rotate-right";

    case "MIRROR":
      return "cil-mirror";

    case "TILT":
      return "cil-tilt";

    case "STRETCH":
      return "cil-stretch";

    default:
      return "";
  }
}

export default function CorrectIncorrectlyWrittenLetters({
  data,
}: CorrectIncorrectlyWrittenLettersProps) {
  const rows = data?.rows ?? [];

  return (
    <div className="cil-worksheet">
      <div className="cil-header">
        <h2 className="cil-title">
          Correct the Incorrectly Written Letters
        </h2>

        {/* <div className="cil-student-info">
          <span>Name: __________________________</span>
          <span>Date: ______________</span>
        </div> */}
      </div>

      <p className="cil-instruction">
        {data?.instruction ||
          "Look at the incorrectly written letters and write them correctly."}
      </p>

      <div className="cil-rows">
        {rows.map((row, index) => (
          <div className="cil-row" key={`${row.correctLetter}-${index}`}>
            <div className="cil-row-number">
              {index + 1}.
            </div>

            <div className="cil-letter-area">
              <span
                className={`cil-incorrect-letter ${getCILStyle(
                  row.incorrectStyle
                )}`}
              >
                {row.incorrectLetter}
              </span>
            </div>

            <div className="cil-correction-area">
              <div className="cil-answer-box">
                <span className="cil-answer-hint">
                  {row.showLetterHint !== false &&
                  data.showLetterHint !== false
                    ? row.correctLetter
                    : ""}
                </span>
              </div>
            </div>
          </div>
        ))}
      </div>

      <div className="cil-footer">
        Rewrite each letter correctly.
      </div>
    </div>
  );
}