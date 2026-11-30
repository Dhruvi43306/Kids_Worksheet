import React from "react";
import "@/styles/worksheet.css";

interface LetterOption {
  letter: string;
  style: string;
  isCorrect: boolean;
}

interface ChooseLetterRow {
  rowNumber: number;
  targetLetter: string;
  options: LetterOption[];
  correctOptionIndex: number;
  showLetterHint?: boolean;
}

interface ChooseCorrectlyFormedLetterData {
  renderKey?: string;
  questionType?: string;
  levelId?: number;
  difficultyId?: number;
  letters?: string[];
  rows?: ChooseLetterRow[];
  showLetterHint?: boolean;
  instruction?: string;
}

interface ChooseCorrectlyFormedLetterProps {
  data: ChooseCorrectlyFormedLetterData;
}

function getCCFLStyle(style: string): string {
  switch (style) {
    case "ROTATE_LEFT":
      return "ccfl-rotate-left";

    case "ROTATE_RIGHT":
      return "ccfl-rotate-right";

    case "MIRROR":
      return "ccfl-mirror";

    case "TILT":
      return "ccfl-tilt";

    case "STRETCH":
      return "ccfl-stretch";

    default:
      return "";
  }
}

export default function ChooseCorrectlyFormedLetter({
  data,
}: ChooseCorrectlyFormedLetterProps) {
  const rows = data?.rows ?? [];

  return (
    <div className="ccfl-worksheet">
      <div className="ccfl-header">
        <h2 className="ccfl-title">
          Choose the Correctly Formed Letter
        </h2>

        {/* <div className="ccfl-student-info">
          <span>Name: __________________________</span>
          <span>Date: ______________</span>
        </div> */}
      </div>

      <p className="ccfl-instruction">
        {data?.instruction ||
          "Choose the correctly formed letter in each row."}
      </p>

      <div className="ccfl-rows">
        {rows.map((row, index) => (
          <div className="ccfl-row" key={`${row.targetLetter}-${index}`}>
            <div className="ccfl-row-number">
              {index + 1}.
            </div>

            <div className="ccfl-target">
              {row.showLetterHint !== false &&
              data.showLetterHint !== false
                ? row.targetLetter
                : "?"}
            </div>

            <div className="ccfl-options">
              {row.options.map((option, optionIndex) => (
                <div
                  className="ccfl-option"
                  key={`${row.targetLetter}-${optionIndex}`}
                >
                  <span
                    className={`ccfl-option-letter ${getCCFLStyle(
                      option.style
                    )}`}
                  >
                    {option.letter}
                  </span>

                  <div className="ccfl-selection-circle" />
                </div>
              ))}
            </div>
          </div>
        ))}
      </div>

      <div className="ccfl-footer">
        Circle the correctly formed letter.
      </div>
    </div>
  );
}