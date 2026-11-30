import React from "react";
import "@/styles/worksheet.css";

interface CompleteWord {
  word: string;
  letters: string[];
  missingPositions: number[];
  missingLetters: string[];
  writingLines: number;
  showGuide: boolean;
}

interface CompleteWordsData {
  renderKey?: string;
  instruction?: string;
  words?: CompleteWord[];
}

interface Props {
  data: CompleteWordsData;
}

export default function CompleteWordsUsingHandwritingLines({
  data,
}: Props) {
  const words = data?.words ?? [];

  return (
    <div className="cwhl-worksheet">
      <div className="cwhl-header">
        <h2 className="cwhl-title">
          Complete the Words
        </h2>
{/* 
        <div className="cwhl-student-info">
          <span>Name: __________________________</span>
          <span>Date: ______________</span>
        </div> */}
      </div>

      <p className="cwhl-instruction">
        {data?.instruction ||
          "Complete each word and write it neatly."}
      </p>

      <div className="cwhl-word-list">
        {words.map((item, index) => (
          <div className="cwhl-word-row" key={`${item.word}-${index}`}>
            <div className="cwhl-number">{index + 1}.</div>

            <div className="cwhl-word-content">
              <div className="cwhl-letter-sequence">
                {item.letters.map((letter, letterIndex) => (
                  <div
                    className={`cwhl-letter-box ${
                      letter === "_"
                        ? "cwhl-missing-letter"
                        : "cwhl-visible-letter"
                    }`}
                    key={`${letterIndex}-${letter}`}
                  >
                    {letter === "_" ? "" : letter}
                  </div>
                ))}
              </div>

              {Array.from(
                { length: item.writingLines || 2 },
                (_, lineIndex) => (
                  <div
                    className="cwhl-writing-area"
                    key={lineIndex}
                  >
                    <div className="cwhl-handwriting-line">
                      <span className="cwhl-top-line" />
                      <span className="cwhl-middle-line" />
                      <span className="cwhl-bottom-line" />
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