import React from "react";
import "@/styles/worksheet.css";
interface MessyWord {
  word: string;
  messyWord: string;
  correctWord: string;
  writingLines: number;
  showGuide: boolean;
}

interface RewriteMessyWordsData {
  renderKey?: string;
  instruction?: string;
  words?: MessyWord[];
}

interface Props {
  data: RewriteMessyWordsData;
}

export default function RewriteMessyWordsNeatly({ data }: Props) {
  const words = data?.words ?? [];

  return (
    <div className="rmwn-worksheet">
      <div className="rmwn-header">
        <h2 className="rmwn-title">Rewrite Messy Words Neatly</h2>

        {/* <div className="rmwn-student-info">
          <span>Name: __________________________</span>
          <span>Date: ______________</span>
        </div> */}
      </div>

      <p className="rmwn-instruction">
        {data?.instruction ||
          "Rewrite each word neatly with correct letter spacing."}
      </p>

      <div className="rmwn-word-list">
        {words.map((item, index) => (
          <div className="rmwn-word-row" key={`${item.word}-${index}`}>
            <div className="rmwn-number">{index + 1}.</div>

            <div className="rmwn-word-content">
              <div className="rmwn-messy-word">
                {item.messyWord}
              </div>

              {Array.from(
                { length: item.writingLines || 2 },
                (_, lineIndex) => (
                  <div
                    className="rmwn-writing-area"
                    key={lineIndex}
                  >
                    <div className="rmwn-handwriting-line">
                      <span className="rmwn-top-line" />
                      <span className="rmwn-middle-line" />
                      <span className="rmwn-bottom-line" />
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