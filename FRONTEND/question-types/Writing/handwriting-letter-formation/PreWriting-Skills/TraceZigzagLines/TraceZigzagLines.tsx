import React from "react";
import "@/styles/worksheet.css";


interface TraceZigzagLineRow {
  rowNumber: number;
  variation: string;
  path: string;
  guidePath?: string;
  showGuide?: boolean;
  complexity?: number;
  spacing?: number;
  pointCount?: number;
}

interface TraceZigzagLinesData {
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
  rows?: TraceZigzagLineRow[];
}

interface TraceZigzagLinesProps {
  data: TraceZigzagLinesData;
}

export default function TraceZigzagLines({
  data,
}: TraceZigzagLinesProps) {
  const rows = data?.rows ?? [];

  return (
    <div className="tzl-worksheet">
      <div className="tzl-header">
        <h2 className="tzl-title">Trace Zigzag Lines</h2>

        {/* <div className="tzl-student-info">
          <span>Name: __________________________</span>
          <span>Date: ______________</span>
        </div> */}
      </div>

      <p className="tzl-instruction">
        {data?.instruction || "Trace the zigzag lines carefully."}
      </p>

      <div className="tzl-rows">
        {rows.map((row, index) => (
          <div className="tzl-row" key={`${row.variation}-${index}`}>
            <div className="tzl-row-number">{index + 1}.</div>

            <div className="tzl-row-content">
              <svg
                className="tzl-svg"
                viewBox="0 0 300 100"
                preserveAspectRatio="none"
                role="img"
                aria-label={`Zigzag line tracing exercise ${index + 1}`}
              >
                <line
                  x1="5"
                  y1="50"
                  x2="295"
                  y2="50"
                  className="tzl-writing-line"
                />

                {row.showGuide !== false && data.showGuide !== false && (
                  <path
                    d={row.guidePath || row.path}
                    className="tzl-guide-path"
                  />
                )}

                <path
                  d={row.path}
                  className="tzl-tracing-path"
                />
              </svg>
            </div>
          </div>
        ))}
      </div>

      <div className="tzl-footer">
        <p>Trace each corner carefully.</p>
      </div>
    </div>
  );
}