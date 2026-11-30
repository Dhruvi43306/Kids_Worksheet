import React from "react";
import "@/styles/worksheet.css";
interface SpacingWord {
  word: string;
  spacedWord: string;
  correctWord: string;
  letters: string[];
  writingLines: number;
  showGuide: boolean;
}

interface LetterSpacingData {
  renderKey?: string;
  instruction?: string;
  words?: SpacingWord[];
}

interface Props {
  data: LetterSpacingData;
}

export default function MaintainCorrectLetterSpacing({
  data,
}: Props) {
  const words = data?.words ?? [];

  return (
    <div className="mcls-worksheet">
      <div className="mcls-header">
        <h2 className="mcls-title">
          Maintain Correct Letter Spacing
        </h2>

        {/* <div className="mcls-student-info">
          <span>Name: __________________________</span>
          <span>Date: ______________</span>
        </div> */}
      </div>

      <p className="mcls-instruction">
        {data?.instruction ||
          "Write each word with even and correct letter spacing."}
      </p>

      <div className="mcls-word-list">
        {words.map((item, index) => (
          <div className="mcls-word-row" key={`${item.word}-${index}`}>
            <div className="mcls-number">{index + 1}.</div>

            <div className="mcls-word-content">
              <div className="mcls-reference-word">
                {item.spacedWord}
              </div>

              <div className="mcls-letter-guide">
                {item.letters.map((letter, letterIndex) => (
                  <div
                    className="mcls-letter-cell"
                    key={`${letterIndex}-${letter}`}
                  >
                    <span>{letter}</span>
                  </div>
                ))}
              </div>

              {Array.from(
                { length: item.writingLines || 2 },
                (_, lineIndex) => (
                  <div
                    className="mcls-writing-area"
                    key={lineIndex}
                  >
                    <div className="mcls-handwriting-line">
                      <span className="mcls-top-line" />
                      <span className="mcls-middle-line" />
                      <span className="mcls-bottom-line" />
                    </div>
                  </div>
                )
              )}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}