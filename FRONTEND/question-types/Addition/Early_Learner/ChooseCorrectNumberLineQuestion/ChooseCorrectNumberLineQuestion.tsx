
import "@/styles/worksheet.css";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";


interface NumberLineOption {
  label: string;
  path: number[];
  finalNumber: number;
  isCorrect: boolean;
}

function ChooseCorrectNumberLineDisplay({
  firstNumber,
  secondNumber,
  options,
  userAnswer,
  showAnswers,
  onAnswerChange,
}: {
  firstNumber: number;
  secondNumber: number;
  options: NumberLineOption[];
  userAnswer: any;
  showAnswers: boolean;
  onAnswerChange: (value: string) => void;
}) {
  const selectedAnswer = String(userAnswer ?? "");

  return (
    <div
      className="generated-question"
      style={{
        width: "100%",
        display: "flex",
        flexDirection: "column",
        alignItems: "stretch",
        gap: "18px",
      }}
    >
      {/* Question equation */}
      <div
        style={{
          fontSize: "1.35rem",
          fontWeight: 800,
          color: "#1e293b",
          textAlign: "center",
        }}
      >
        {firstNumber} + {secondNumber} = ?
      </div>

      {/* Question instruction */}
      <div
        style={{
          color: "#475569",
          textAlign: "center",
        }}
      >
        Choose the number line that correctly shows the addition.
      </div>

      {/* Options displayed vertically */}
      <div
        style={{
          display: "flex",
          flexDirection: "column",
          gap: "12px",
          width: "100%",
        }}
      >
        {options.map((option, index) => {
          const selected = selectedAnswer === option.label;

          const borderColor = showAnswers
            ? option.isCorrect
              ? "#22c55e"
              : selected
                ? "#ef4444"
                : "#cbd5e1"
            : selected
              ? "#6366f1"
              : "#cbd5e1";

          return (
            <button
              key={`${option.label}-${index}`}
              type="button"
              disabled={showAnswers}
              onClick={() => onAnswerChange(option.label)}
              style={{
                width: "100%",
                display: "flex",
                flexDirection: "row",
                alignItems: "center",
                justifyContent: "flex-start",
                gap: "12px",
                padding: "14px 18px",
                border: `2px solid ${borderColor}`,
                borderRadius: "10px",
                background: selected ? "#eef2ff" : "#ffffff",
                color: "#334155",
                cursor: showAnswers ? "default" : "pointer",
                fontSize: "16px",
                fontWeight: 600,
                textAlign: "left",
                transition: "border-color 0.2s ease",
              }}
            >
              {/* Option label */}
              <span
                style={{
                  fontWeight: 800,
                  minWidth: "24px",
                  flexShrink: 0,
                }}
              >
                {option.label})
              </span>

              {/* Number line path */}
              <span
                style={{
                  fontWeight: 600,
                  lineHeight: 1.6,
                  overflowWrap: "anywhere",
                }}
              >
                {option.path.join(" → ")}
              </span>
            </button>
          );
        })}
      </div>

      {/* Correct answer feedback */}
      {showAnswers && (
        <div
          style={{
            fontWeight: 700,
            color: "#15803d",
            textAlign: "center",
          }}
        >
          Correct answer:{" "}
          {options.find((option) => option.isCorrect)?.label}
        </div>
      )}
    </div>
  );
}

export default function ChooseCorrectNumberLineQuestion({
  question,
  data,
  userAnswer,
  showAnswers,
  onAnswerChange,
}: QuestionRendererProps) {

  // Read backend and legacy frontend property names.
  const rawOptions =
    data?.numberLineOptions ?? data?.options ?? [];

  // Normalize PascalCase and camelCase JSON properties.
const numberLineOptions: NumberLineOption[] =
  Array.isArray(rawOptions)
    ? rawOptions.map((option: any) => ({
        label: String(option.Label ?? option.label ?? ""),

        path: Array.isArray(option.Path ?? option.path)
          ? option.Path ?? option.path
          : [],

        finalNumber: Number(
          option.FinalNumber ?? option.finalNumber
        ),

        isCorrect: Boolean(
          option.IsCorrect ?? option.isCorrect
        ),
      }))
    : [];

  // Read question numbers.
  const firstNumber = Number(data?.firstNumber);
  const secondNumber = Number(data?.secondNumber);

  const correctTotal =
    data?.total ??
    data?.correctTotal ??
    firstNumber + secondNumber;

  // Read number-line range.
  const min = Number(data?.numberLine?.min ?? 0);
  const max = Number(data?.numberLine?.max ?? 20);

  // Validate complete question data.
  if (
    numberLineOptions.length < 2 ||
    !Number.isFinite(firstNumber) ||
    !Number.isFinite(secondNumber) ||
    !Number.isFinite(Number(correctTotal)) ||
    !Number.isFinite(min) ||
    !Number.isFinite(max) ||
    numberLineOptions.some(
      (option) =>
        !option.label ||
        !Array.isArray(option.path) ||
        option.path.length === 0 ||
        !Number.isFinite(option.finalNumber)
    )
  ) {
    return (
      <div
        className="generated-question"
        style={{
          padding: "20px",
          color: "#dc2626",
          fontWeight: 700,
          textAlign: "center",
        }}
      >
        Choose-correct-number-line data is incomplete.
      </div>
    );
  }

  return (
    <ChooseCorrectNumberLineDisplay
      firstNumber={firstNumber}
      secondNumber={secondNumber}
      options={numberLineOptions}
      userAnswer={userAnswer}
      showAnswers={showAnswers}
      onAnswerChange={onAnswerChange}
    />
  );
}
