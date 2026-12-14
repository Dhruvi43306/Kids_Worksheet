
"use client";

import React from "react";
import "@/styles/worksheet.css";

interface OddEvenQuestionData {
  renderKey?: string;
  questionType?: string;
  title?: string;
  numberA?: number;
  numberB?: number;
  rule?: string;
  options?: string[];
  columns?: string[];
  rows?: {
    numberA: number;
    numberB: number;
    operation: string;
    resultParity: string;
    isMissing?: boolean;
  }[];
  firstNumber?: number;
  secondNumber?: number;
  statement?: string;
  numbers?: number[];
  selectionMode?: string;
  answerMode?: string;
  answerType?: string;
  minSelections?: number;
  maxSelections?: number;
}

interface OddEvenWithRuleCheckerProps {
  questionData: OddEvenQuestionData | string;
  userAnswer?: string | string[] | null;
  onAnswerChange: (answer: string | string[]) => void;
  correctAnswers?: unknown;
  showAnswers?: boolean;
}

const QUESTION_TYPES = {
  RULE: "ODD_EVEN_RULE_VALIDATION",
  OPERATION: "ODD_EVEN_OPERATION_TABLE",
  CONSECUTIVE: "ODD_EVEN_CONSECUTIVE_PAIR_REASONING",
  SAME_PARITY: "ODD_EVEN_SAME_PARITY_PAIR",
};

const parseQuestionData = (
  data: OddEvenQuestionData | string
): OddEvenQuestionData => {
  if (typeof data === "string") {
    try {
      return JSON.parse(data);
    } catch {
      return {};
    }
  }

  return data ?? {};
};

const parseAnswerArray = (value: unknown): string[] => {
  if (Array.isArray(value)) {
    return value.map(String);
  }

  if (typeof value === "string") {
    try {
      const parsed = JSON.parse(value);

      if (Array.isArray(parsed)) {
        return parsed.map(String);
      }
    } catch {
      // A normal string answer is not an array.
    }

    return value ? [value] : [];
  }

  return [];
};

const getSingleAnswer = (value: unknown): string => {
  if (Array.isArray(value)) {
    return String(value[0] ?? "");
  }

  if (typeof value === "string") {
    try {
      const parsed = JSON.parse(value);

      if (Array.isArray(parsed)) {
        return String(parsed[0] ?? "");
      }
    } catch {
      // Use the original string.
    }

    return value;
  }

  if (value === null || value === undefined) {
    return "";
  }

  return String(value);
};

export default function OddEvenWithRuleChecker({
  questionData,
  userAnswer,
  onAnswerChange,
  correctAnswers,
  showAnswers = false,
}: OddEvenWithRuleCheckerProps) {
  const data = parseQuestionData(questionData);

  const selectedAnswers = parseAnswerArray(userAnswer);
  const correctAnswerArray = parseAnswerArray(correctAnswers);
  const correctSingleAnswer = getSingleAnswer(correctAnswers);

  const questionType = data.questionType ?? "";

  const isSelected = (value: string) =>
    selectedAnswers.includes(value);

  const isCorrectSelection = (value: string) =>
    correctAnswerArray.includes(value);

  const handleSingleAnswer = (value: string) => {
    onAnswerChange(value);
  };

  const handleMultipleAnswer = (value: string) => {
    const updated = selectedAnswers.includes(value)
      ? selectedAnswers.filter((item) => item !== value)
      : selectedAnswers.length < (data.maxSelections ?? 2)
        ? [...selectedAnswers, value]
        : selectedAnswers;

    onAnswerChange(JSON.stringify(updated));
  };

  const getChoiceClass = (value: string) => {
    const selected = isSelected(value);
    const correct = showAnswers && (
      correctAnswerArray.includes(value) ||
      correctSingleAnswer === value
    );

    if (showAnswers && correct) {
      return "oewrc-choice oewrc-correct";
    }

    if (showAnswers && selected && !correct) {
      return "oewrc-choice oewrc-incorrect";
    }

    return selected
      ? "oewrc-choice oewrc-selected"
      : "oewrc-choice";
  };

  const renderChoice = (
    value: string,
    index: number,
    multiple = false
  ) => {
    const selected = isSelected(value);

    return (
      <button
        key={`${value}-${index}`}
        type="button"
        className={getChoiceClass(value)}
        onClick={() =>
          multiple
            ? handleMultipleAnswer(value)
            : handleSingleAnswer(value)
        }
        disabled={showAnswers}
        aria-pressed={selected}
      >
        <span className="oewrc-choice-indicator">
          {multiple
            ? selected
              ? "✓"
              : String.fromCharCode(65 + index)
            : String.fromCharCode(65 + index)}
        </span>

        <span className="oewrc-choice-text">{value}</span>

        {showAnswers && correctAnswerArray.includes(value) && (
          <span className="oewrc-result-icon">✓</span>
        )}

        {showAnswers &&
          selected &&
          !correctAnswerArray.includes(value) &&
          correctSingleAnswer !== value && (
            <span className="oewrc-result-icon">✕</span>
          )}
      </button>
    );
  };

  // --------------------------------------------------
  // 242 - ODD EVEN RULE VALIDATION
  // --------------------------------------------------

  if (questionType === QUESTION_TYPES.RULE) {
    const options = data.options ?? ["True", "False"];

    return (
      <div className="oewrc-container">
        <div className="oewrc-header">
          <span className="oewrc-icon">⚖️</span>
          <div>
            <h3 className="oewrc-title">
              {data.title ?? "Odd/Even Rule Checker"}
            </h3>
            <p className="oewrc-subtitle">
              Think carefully about the rule!
            </p>
          </div>
        </div>

        <div className="oewrc-rule-card">
          <span className="oewrc-card-label">MATH RULE</span>
          <p className="oewrc-rule-text">{data.rule}</p>
        </div>

        <p className="oewrc-instruction">
          Is this mathematical rule correct?
        </p>

        <div className="oewrc-choice-grid">
          {options.map((option, index) =>
            renderChoice(option, index)
          )}
        </div>

        {showAnswers && (
          <div className="oewrc-feedback">
            <span>Correct answer:</span>
            <strong>{correctSingleAnswer}</strong>
          </div>
        )}
      </div>
    );
  }

  // --------------------------------------------------
  // 243 - COMPLETE THE PARITY OPERATION TABLE
  // --------------------------------------------------

  if (questionType === QUESTION_TYPES.OPERATION) {
    const row = data.rows?.[0];

    return (
      <div className="oewrc-container">
        <div className="oewrc-header">
          <span className="oewrc-icon">📊</span>
          <div>
            <h3 className="oewrc-title">
              {data.title ?? "Complete the Parity Operation Table"}
            </h3>
            <p className="oewrc-subtitle">
              Calculate the result and identify its parity.
            </p>
          </div>
        </div>

        {row && (
          <div className="oewrc-table-wrapper">
            <table className="oewrc-table">
              <thead>
                <tr>
                  {(data.columns ?? [
                    "Number A",
                    "Number B",
                    "Operation",
                    "Parity",
                  ]).map((column, index) => (
                    <th key={index}>{column}</th>
                  ))}
                </tr>
              </thead>

              <tbody>
                <tr>
                  <td>{row.numberA}</td>
                  <td>{row.numberB}</td>
                  <td className="oewrc-operation">
                    {row.operation}
                  </td>
                  <td>
                    <span className="oewrc-missing">
                      {showAnswers
                        ? correctSingleAnswer || row.resultParity
                        : row.resultParity}
                    </span>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        )}

        <p className="oewrc-instruction">
          Is the result odd or even?
        </p>

        <div className="oewrc-choice-grid">
          {(data.options ?? ["Odd", "Even"]).map(
            (option, index) => renderChoice(option, index)
          )}
        </div>

        {showAnswers && (
          <div className="oewrc-feedback">
            <span>Correct parity:</span>
            <strong>{correctSingleAnswer}</strong>
          </div>
        )}
      </div>
    );
  }

  // --------------------------------------------------
  // 244 - CONSECUTIVE NUMBER PAIR CHALLENGE
  // --------------------------------------------------

  if (questionType === QUESTION_TYPES.CONSECUTIVE) {
    const first = data.firstNumber;
    const second = data.secondNumber;

    return (
      <div className="oewrc-container">
        <div className="oewrc-header">
          <span className="oewrc-icon">🔢</span>
          <div>
            <h3 className="oewrc-title">
              {data.title ?? "Consecutive Number Pair Challenge"}
            </h3>
            <p className="oewrc-subtitle">
              Explore two numbers next to each other.
            </p>
          </div>
        </div>

        <div className="oewrc-number-pair">
          {[first, second].map((number, index) => (
            <React.Fragment key={index}>
              <button
                type="button"
                className={getChoiceClass(String(number))}
                onClick={() =>
                  handleSingleAnswer(String(number))
                }
                disabled={showAnswers}
              >
                <span className="oewrc-number">
                  {number}
                </span>

                <span className="oewrc-number-label">
                  Number {index + 1}
                </span>

                {showAnswers &&
                  correctSingleAnswer === String(number) && (
                    <span className="oewrc-result-icon">✓</span>
                  )}
              </button>

              {index === 0 && (
                <span className="oewrc-pair-arrow">→</span>
              )}
            </React.Fragment>
          ))}
        </div>

        <p className="oewrc-instruction">
          {data.statement ?? "Which number is odd?"}
        </p>

        {showAnswers && (
          <div className="oewrc-feedback">
            <span>Correct answer:</span>
            <strong>{correctSingleAnswer}</strong>
          </div>
        )}
      </div>
    );
  }

  // --------------------------------------------------
  // 245 - SAME PARITY PAIR FINDER
  // --------------------------------------------------

  if (questionType === QUESTION_TYPES.SAME_PARITY) {
    const numbers = data.numbers ?? [];

    return (
      <div className="oewrc-container">
        <div className="oewrc-header">
          <span className="oewrc-icon">🧩</span>
          <div>
            <h3 className="oewrc-title">
              {data.title ?? "Same-Parity Pair Finder"}
            </h3>
            <p className="oewrc-subtitle">
              Find the two numbers that follow the same parity.
            </p>
          </div>
        </div>

        <div className="oewrc-number-grid">
          {numbers.map((number, index) =>
            renderChoice(String(number), index, true)
          )}
        </div>

        <div className="oewrc-selection-hint">
          <span className="oewrc-hint-icon">💡</span>
          Select exactly two numbers.
          <span className="oewrc-selection-count">
            {selectedAnswers.length}/2 selected
          </span>
        </div>

        {showAnswers && (
          <div className="oewrc-feedback">
            <span>Correct pair:</span>
            <strong>{correctAnswerArray.join(" and ")}</strong>
          </div>
        )}
      </div>
    );
  }

  // --------------------------------------------------
  // UNKNOWN QUESTION TYPE
  // --------------------------------------------------

  return (
    <div className="oewrc-container oewrc-error">
      <span className="oewrc-error-icon">⚠️</span>
      <h3>Question type not supported</h3>
      <p>{questionType || "Missing questionType in QuestionDataJson"}</p>
    </div>
  );
}
