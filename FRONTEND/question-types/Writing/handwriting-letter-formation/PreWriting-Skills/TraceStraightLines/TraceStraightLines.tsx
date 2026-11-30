import React from "react";
import "@/styles/worksheet.css";

interface TraceStraightLineRow {
  rowNumber: number;
  variation: string;
  path: string;
  guidePath?: string;
  showGuide?: boolean;
  complexity?: number;
  spacing?: number;
}

interface TraceStraightLinesData {
  renderKey?: string;
  questionType?: string;
  levelId?: number;
  difficultyId?: number;
  pathCount?: number;
  complexity?: number;
  spacing?: number;
  pointCount?: number;
  showGuide?: boolean;
  isMixed?: boolean;
  instruction?: string;
  rows?: TraceStraightLineRow[];
}

interface TraceStraightLinesProps {
  data: TraceStraightLinesData;
}

export default function TraceStraightLines({
  data,
}: TraceStraightLinesProps) {
  const rows = data?.rows ?? [];

  return (
    <div className="tsl-worksheet">
      <div className="tsl-header">
        <h2 className="tsl-title">Trace Straight Lines</h2>

        {/* <div className="tsl-student-info">
          <span>Name: __________________________</span>
          <span>Date: ______________</span>
        </div> */}
      </div>

      <p className="tsl-instruction">
        {data?.instruction || "Trace the straight lines carefully."}
      </p>

      <div className="tsl-rows">
        {rows.map((row, index) => (
          <div className="tsl-row" key={`${row.variation}-${index}`}>
            <div className="tsl-row-number">{index + 1}.</div>

            <div className="tsl-row-content">
              <svg
                className="tsl-svg"
                viewBox="0 0 300 100"
                preserveAspectRatio="none"
                role="img"
                aria-label={`Straight line tracing exercise ${index + 1}`}
              >
                <line
                  x1="5"
                  y1="50"
                  x2="295"
                  y2="50"
                  className="tsl-writing-line"
                />

                {row.showGuide !== false && data.showGuide !== false && (
                  <path
                    d={row.guidePath || row.path}
                    className="tsl-guide-path"
                  />
                )}

                <path
                  d={row.path}
                  className="tsl-tracing-path"
                />
              </svg>
            </div>
          </div>
        ))}
      </div>

      <div className="tsl-footer">
        <p>Keep your pencil on the dotted line.</p>
      </div>
    </div>
  );
}