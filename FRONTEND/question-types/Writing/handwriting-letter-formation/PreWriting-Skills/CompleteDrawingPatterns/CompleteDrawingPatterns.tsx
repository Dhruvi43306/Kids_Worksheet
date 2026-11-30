import React from "react";
import "@/styles/worksheet.css";


interface DrawingPatternItem {
  position: number;
  shape: string | null;
  isMissing: boolean;
  expectedShape?: string | null;
}

interface DrawingPatternRow {
  rowNumber: number;
  patternName: string;
  patternShapes?: string[];
  items: DrawingPatternItem[];
  missingPositions?: number[];
  showGuide?: boolean;
  complexity?: number;
  spacing?: number;
}

interface CompleteDrawingPatternsData {
  renderKey?: string;
  questionType?: string;
  levelId?: number;
  difficultyId?: number;
  pathCount?: number;
  complexity?: number;
  spacing?: number;
  pointCount?: number;
  patternRepeatCount?: number;
  showGuide?: boolean;
  isMixed?: boolean;
  instruction?: string;
  rows?: DrawingPatternRow[];
}

interface CompleteDrawingPatternsProps {
  data: CompleteDrawingPatternsData;
}

function CDPShape({ shape }: { shape: string }) {
  const normalizedShape = (shape || "").toUpperCase();

  switch (normalizedShape) {
    case "CIRCLE":
      return (
        <svg viewBox="0 0 100 100" className="cdp-shape-svg">
          <circle
            cx="50"
            cy="50"
            r="34"
            className="cdp-shape"
          />
        </svg>
      );

    case "SQUARE":
      return (
        <svg viewBox="0 0 100 100" className="cdp-shape-svg">
          <rect
            x="18"
            y="18"
            width="64"
            height="64"
            className="cdp-shape"
          />
        </svg>
      );

    case "TRIANGLE":
      return (
        <svg viewBox="0 0 100 100" className="cdp-shape-svg">
          <polygon
            points="50,14 88,82 12,82"
            className="cdp-shape"
          />
        </svg>
      );

    case "STAR":
      return (
        <svg viewBox="0 0 100 100" className="cdp-shape-svg">
          <polygon
            points="50,8 61,36 91,36 67,55 76,86 50,67 24,86 33,55 9,36 39,36"
            className="cdp-shape"
          />
        </svg>
      );

    case "DIAMOND":
      return (
        <svg viewBox="0 0 100 100" className="cdp-shape-svg">
          <polygon
            points="50,10 90,50 50,90 10,50"
            className="cdp-shape"
          />
        </svg>
      );

    default:
      return (
        <div className="cdp-unknown-shape">
          ?
        </div>
      );
  }
}

export default function CompleteDrawingPatterns({
  data,
}: CompleteDrawingPatternsProps) {
  const rows = data?.rows ?? [];

  return (
    <div className="cdp-worksheet">
      <div className="cdp-header">
        <h2 className="cdp-title">Complete the Drawing Patterns</h2>

        {/* <div className="cdp-student-info">
          <span>Name: __________________________</span>
          <span>Date: ______________</span>
        </div> */}
      </div>

      <p className="cdp-instruction">
        {data?.instruction ||
          "Look at each pattern and draw the missing shapes."}
      </p>

      <div className="cdp-rows">
        {rows.map((row, rowIndex) => (
          <div className="cdp-row" key={`${row.patternName}-${rowIndex}`}>
            <div className="cdp-row-number">
              {rowIndex + 1}.
            </div>

            <div className="cdp-pattern-area">
              <div className="cdp-pattern-items">
                {row.items.map((item, itemIndex) => (
                  <div
                    className={`cdp-pattern-item ${
                      item.isMissing
                        ? "cdp-missing-item"
                        : "cdp-filled-item"
                    }`}
                    key={`${rowIndex}-${item.position}-${itemIndex}`}
                  >
                    {item.isMissing ? (
                      <div className="cdp-answer-box">
                        <div className="cdp-answer-guide" />
                      </div>
                    ) : (
                      <CDPShape shape={item.shape || ""} />
                    )}
                  </div>
                ))}
              </div>
            </div>
          </div>
        ))}
      </div>

      <div className="cdp-footer">
        <p>Draw the missing shapes to complete each pattern.</p>
      </div>
    </div>
  );
}