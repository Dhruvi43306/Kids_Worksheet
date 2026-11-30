import React from "react";
import "@/styles/worksheet.css";


interface TraceCurvedLineRow {
  rowNumber: number;
  variation: string;
  path: string;
  guidePath?: string;
  showGuide?: boolean;
  complexity?: number;
  spacing?: number;
  pointCount?: number;
}

interface TraceCurvedLinesData {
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
  rows?: TraceCurvedLineRow[];
}

interface TraceCurvedLinesProps {
  data: TraceCurvedLinesData;
}

export default function TraceCurvedLines({
  data,
}: TraceCurvedLinesProps) {
  const rows = data?.rows ?? [];

  return (
    <div className="tcl-worksheet">
      <div className="tcl-header">
        <h2 className="tcl-title">Trace Curved Lines</h2>

        {/* <div className="tcl-student-info">
          <span>Name: __________________________</span>
          <span>Date: ______________</span>
        </div> */}
      </div>

      <p className="tcl-instruction">
        {data?.instruction || "Trace the curved lines carefully."}
      </p>

      <div className="tcl-rows">
        {rows.map((row, index) => (
          <div className="tcl-row" key={`${row.variation}-${index}`}>
            <div className="tcl-row-number">{index + 1}.</div>

            <div className="tcl-row-content">
              <svg
                className="tcl-svg"
                viewBox="0 0 300 100"
                preserveAspectRatio="none"
                role="img"
                aria-label={`Curved line tracing exercise ${index + 1}`}
              >
                <line
                  x1="5"
                  y1="50"
                  x2="295"
                  y2="50"
                  className="tcl-writing-line"
                />

                {row.showGuide !== false && data.showGuide !== false && (
                  <path
                    d={row.guidePath || row.path}
                    className="tcl-guide-path"
                  />
                )}

                <path
                  d={row.path}
                  className="tcl-tracing-path"
                />
              </svg>
            </div>
          </div>
        ))}
      </div>

      <div className="tcl-footer">
        <p>Follow each curve with your pencil.</p>
      </div>
    </div>
  );
}