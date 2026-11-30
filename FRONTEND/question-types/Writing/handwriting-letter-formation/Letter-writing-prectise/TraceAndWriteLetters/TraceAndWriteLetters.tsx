import React from "react";
import "@/styles/worksheet.css";

interface TraceWriteRow {
  rowNumber: number;
  letter: string;
  uppercaseLetter: string;
  traceLetter: string;
  writeLetter: string;
  showTracingGuide?: boolean;
  showLetterHint?: boolean;
}

interface TraceAndWriteLettersData {
  renderKey?: string;
  questionType?: string;
  levelId?: number;
  difficultyId?: number;
  letters?: string[];
  rows?: TraceWriteRow[];
  showTracingGuide?: boolean;
  showLetterHint?: boolean;
  instruction?: string;
}

interface TraceAndWriteLettersProps {
  data: TraceAndWriteLettersData;
}

export default function TraceAndWriteLetters({
  data,
}: TraceAndWriteLettersProps) {
  const rows = data?.rows ?? [];

  return (
    <div className="tal-worksheet">
      <div className="tal-header">
        <h2 className="tal-title">Trace and Write Letters</h2>

        {/* <div className="tal-student-info">
          <span>Name: __________________________</span>
          <span>Date: ______________</span>
        </div> */}
      </div>

      <p className="tal-instruction">
        {data?.instruction || "Trace the letters and then write them yourself."}
      </p>

      <div className="tal-rows">
        {rows.map((row, index) => (
          <div className="tal-row" key={`${row.letter}-${index}`}>
            <div className="tal-row-number">{index + 1}.</div>

            <div className="tal-letter-reference">
              {row.showLetterHint !== false && data.showLetterHint !== false && (
                <span className="tal-uppercase">
                  {row.uppercaseLetter}
                </span>
              )}
            </div>

            <div className="tal-trace-area">
              <span
                className={`tal-trace-letter ${
                  row.showTracingGuide === false ||
                  data.showTracingGuide === false
                    ? "tal-no-guide"
                    : ""
                }`}
              >
                {row.traceLetter}
              </span>
            </div>

            <div className="tal-write-area">
              <div className="tal-write-box">
                <span className="tal-write-placeholder">
                  {row.showLetterHint !== false && data.showLetterHint !== false
                    ? row.writeLetter
                    : ""}
                </span>
              </div>
            </div>
          </div>
        ))}
      </div>

      <div className="tal-footer">
        Trace first. Then write the letter on your own.
      </div>
    </div>
  );
}