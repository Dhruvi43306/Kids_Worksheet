import React from "react";
import "@/styles/worksheet.css";

interface HandwritingLetterRow {
  rowNumber: number;
  letter: string;
  uppercaseLetter: string;
  showLetterHint?: boolean;
}

interface WriteLettersOnHandwritingLinesData {
  renderKey?: string;
  questionType?: string;
  levelId?: number;
  difficultyId?: number;
  letters?: string[];
  rows?: HandwritingLetterRow[];
  showLetterHint?: boolean;
  instruction?: string;
}

interface WriteLettersOnHandwritingLinesProps {
  data: WriteLettersOnHandwritingLinesData;
}

export default function WriteLettersOnHandwritingLines({
  data,
}: WriteLettersOnHandwritingLinesProps) {
  const rows = data?.rows ?? [];

  return (
    <div className="whl-worksheet">
      <div className="whl-header">
        <h2 className="whl-title">Write Letters on Handwriting Lines</h2>

        {/* <div className="whl-student-info">
          <span>Name: __________________________</span>
          <span>Date: ______________</span>
        </div> */}
      </div>

      <p className="whl-instruction">
        {data?.instruction ||
          "Write each letter neatly on the handwriting lines."}
      </p>

      <div className="whl-rows">
        {rows.map((row, index) => (
          <div className="whl-row" key={`${row.letter}-${index}`}>
            <div className="whl-row-number">
              {index + 1}.
            </div>

            <div className="whl-reference">
              {row.showLetterHint !== false &&
              data.showLetterHint !== false ? (
                <div className="whl-reference-letters">
                  <span className="whl-uppercase">
                    {row.uppercaseLetter}
                  </span>

                  <span className="whl-lowercase">
                    {row.letter}
                  </span>
                </div>
              ) : null}
            </div>

            <div className="whl-practice-area">
              <div className="whl-handwriting-line">
                <div className="whl-top-line" />
                <div className="whl-middle-line" />
                <div className="whl-bottom-line" />

                <span className="whl-practice-hint">
                  {row.showLetterHint !== false &&
                  data.showLetterHint !== false
                    ? row.letter
                    : ""}
                </span>
              </div>

              <div className="whl-handwriting-line whl-second-line">
                <div className="whl-top-line" />
                <div className="whl-middle-line" />
                <div className="whl-bottom-line" />
              </div>
            </div>
          </div>
        ))}
      </div>

      <div className="whl-footer">
        Keep your letters between the handwriting lines.
      </div>
    </div>
  );
}