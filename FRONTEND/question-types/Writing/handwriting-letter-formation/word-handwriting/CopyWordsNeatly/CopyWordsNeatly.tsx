import React from "react";
import "@/styles/worksheet.css";
interface CopyWord {
  word: string;
  referenceWord: string;
  writingLines: number;
  showGuide: boolean;
}

interface CopyWordsNeatlyData {
  renderKey?: string;
  instruction?: string;
  words?: CopyWord[];
}

interface Props {
  data: CopyWordsNeatlyData;
}

export default function CopyWordsNeatly({ data }: Props) {
  const words = data?.words ?? [];

  return (
    <div className="cwn-worksheet">
      <div className="cwn-header">
        <h2 className="cwn-title">Copy Words Neatly</h2>
        {/* <div className="cwn-student-info">
          <span>Name: __________________________</span>
          <span>Date: ______________</span>
        </div> */}
      </div>

      <p className="cwn-instruction">
        {data?.instruction || "Copy each word neatly on the handwriting lines."}
      </p>

      <div className="cwn-word-list">
        {words.map((item, index) => (
          <div className="cwn-word-row" key={`${item.word}-${index}`}>
            <div className="cwn-number">{index + 1}.</div>

            <div className="cwn-word-content">
              <div className="cwn-reference-word">
                {item.referenceWord || item.word}
              </div>

              {Array.from(
                { length: item.writingLines || 2 },
                (_, lineIndex) => (
                  <div
                    className="cwn-writing-area"
                    key={lineIndex}
                  >
                    <div className="cwn-handwriting-line">
                      <span className="cwn-top-line" />
                      <span className="cwn-middle-line" />
                      <span className="cwn-bottom-line" />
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