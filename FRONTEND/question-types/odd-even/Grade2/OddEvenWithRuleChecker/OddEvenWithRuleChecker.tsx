
"use client";

import React from "react";
import "@/styles/worksheet.css";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";

interface OddEvenQuestionData {
  renderKey?: string;
  questionType?: string;
  title?: string;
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

const QUESTION_TYPES = {
  RULE: "ODD_EVEN_RULE_VALIDATION",
  OPERATION: "ODD_EVEN_OPERATION_TABLE",
  CONSECUTIVE: "ODD_EVEN_CONSECUTIVE_PAIR_REASONING",
  SAME_PARITY: "ODD_EVEN_SAME_PARITY_PAIR",
} as const;

type DataRecord = Record<string, unknown>;

const toRecord = (value: unknown): DataRecord => {
  if (value && typeof value === "object" && !Array.isArray(value)) {
    return value as DataRecord;
  }

  return {};
};

const parseQuestionData = (value: unknown): OddEvenQuestionData => {
  if (typeof value === "string") {
    try {
      return JSON.parse(value) as OddEvenQuestionData;
    } catch {
      return {};
    }
  }

  return toRecord(value) as OddEvenQuestionData;
};

const parseAnswers = (value: unknown): string[] => {
  if (Array.isArray(value)) {
    return value.map(String);
  }

  if (typeof value !== "string" || !value.trim()) {
    return [];
  }

  try {
    const parsed: unknown = JSON.parse(value);

    if (Array.isArray(parsed)) {
      return parsed.map(String);
    }

    if (typeof parsed === "string") {
      return [parsed];
    }
  } catch {
    // A normal text answer is expected.
  }

  return [value];
};

export default function OddEvenWithRuleChecker({
  question,
  data,
  userAnswer,
  onAnswerChange,
  correctAnswers,
  showAnswers,
}: QuestionRendererProps) {
  /*
   * IMPORTANT:
   * Your application's renderer passes `data`, not `questionData`.
   * Use data first and QuestionDataJson as a fallback.
   */
  const questionRecord = toRecord(question);

  const rawQuestionData =
    data ??
    questionRecord.QuestionDataJson ??
    questionRecord.questionDataJson ??
    questionRecord.questionData ??
    {};

  const questionData = parseQuestionData(rawQuestionData);

  const questionType = String(
    questionData.questionType ??
    questionRecord.questionTypeCode ??
    questionRecord.QuestionTypeCode ??
    questionRecord.code ??
    ""
  )
    .trim()
    .toUpperCase();

  const selectedAnswers = parseAnswers(userAnswer);
  const correctAnswerArray = parseAnswers(correctAnswers);

  const correctSingleAnswer = correctAnswerArray[0] ?? "";

  const isSelected = (value: string) =>
    selectedAnswers.includes(value);

  const isCorrect = (value: string) =>
    correctAnswerArray.includes(value);

  const handleSingleAnswer = (value: string) => {
    if (showAnswers) return;
    onAnswerChange(value);
  };

  const handleMultipleAnswer = (value: string) => {
    if (showAnswers) return;

    const maximum = questionData.maxSelections ?? 2;

    const updated = selectedAnswers.includes(value)
      ? selectedAnswers.filter((item) => item !== value)
      : selectedAnswers.length < maximum
        ? [...selectedAnswers, value]
        : selectedAnswers;

    onAnswerChange(JSON.stringify(updated));
  };

  const getChoiceClass = (value: string) => {
    const selected = isSelected(value);
    const correct = isCorrect(value);

    if (showAnswers && correct) {
      return "oewrc-choice oewrc-correct";
    }

    if (showAnswers && selected && !correct) {
      return "oewrc-choice oewrc-incorrect";
    }

    if (selected) {
      return "oewrc-choice oewrc-selected";
    }

    return "oewrc-choice";
  };

  const renderChoice = (
    value: string,
    index: number,
    multiple = false
  ) => {
    const selected = isSelected(value);
    const correct = isCorrect(value);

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
        disabled={!!showAnswers}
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

        {showAnswers && correct && (
          <span className="oewrc-result-icon">✓</span>
        )}

        {showAnswers && selected && !correct && (
          <span className="oewrc-result-icon">✕</span>
        )}
      </button>
    );
  };

  // --------------------------------------------------
  // 242 - ODD / EVEN RULE VALIDATION
  // --------------------------------------------------

  if (questionType === QUESTION_TYPES.RULE) {
    const options = questionData.options ?? ["True", "False"];

    return (
      <div className="oewrc-container">
        {/* <div className="oewrc-header">
          <span className="oewrc-icon">⚖️</span>

          <div>
            <h3 className="oewrc-title">
              {questionData.title ?? "Odd/Even Rule Checker"}
            </h3>

            <p className="oewrc-subtitle">
              Think carefully about the mathematical rule!
            </p>
          </div>
        </div> */}

        <div className="oewrc-rule-card">
          <span className="oewrc-card-label">MATH RULE</span>
          <p className="oewrc-rule-text">{questionData.rule}</p>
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
    const row = questionData.rows?.[0];

    const columns = questionData.columns ?? [
      "Number A",
      "Number B",
      "Operation",
      "Parity",
    ];

    return (
      <div className="oewrc-container">
        {/* <div className="oewrc-header">
          <span className="oewrc-icon">📊</span>

          <div>
            <h3 className="oewrc-title">
              {questionData.title ??
                "Complete the Parity Operation Table"}
            </h3>

            <p className="oewrc-subtitle">
              Calculate the result and identify its parity.
            </p>
          </div>
        </div> */}

        {row && (
          <div className="oewrc-table-wrapper">
            <table className="oewrc-table">
              <thead>
                <tr>
                  {columns.map((column, index) => (
                    <th key={`${column}-${index}`}>
                      {column}
                    </th>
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
                        ? correctSingleAnswer
                        : row.isMissing
                          ? "?"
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
          {(questionData.options ?? ["Odd", "Even"]).map(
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
    const first = questionData.firstNumber;
    const second = questionData.secondNumber;

    const numbers = [first, second].filter(
      (number): number is number =>
        typeof number === "number" && Number.isFinite(number)
    );

    return (
      <div className="oewrc-container">
        {/* <div className="oewrc-header">
          <span className="oewrc-icon">🔢</span>

          <div>
            <h3 className="oewrc-title">
              {questionData.title ??
                "Consecutive Number Pair Challenge"}
            </h3>

            <p className="oewrc-subtitle">
              Explore two numbers next to each other.
            </p>
          </div>
        </div> */}

        <div className="oewrc-number-pair">
          {numbers.map((number, index) => {
            const value = String(number);

            return (
              <React.Fragment key={number}>
                <button
                  type="button"
                  className={getChoiceClass(value)}
                  onClick={() => handleSingleAnswer(value)}
                  disabled={!!showAnswers}
                  aria-pressed={isSelected(value)}
                >
                  <span className="oewrc-number">
                    {number}
                  </span>

                  <span className="oewrc-number-label">
                    Number {index + 1}
                  </span>

                  {showAnswers && isCorrect(value) && (
                    <span className="oewrc-result-icon">✓</span>
                  )}
                </button>

                {index === 0 && (
                  <span className="oewrc-pair-arrow">→</span>
                )}
              </React.Fragment>
            );
          })}
        </div>

        <p className="oewrc-instruction">
          {questionData.statement ?? "Which number is odd?"}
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
    const numbers = questionData.numbers ?? [];

    return (
      <div className="oewrc-container">
        {/* <div className="oewrc-header">
          <span className="oewrc-icon">🧩</span>

          <div>
            <h3 className="oewrc-title">
              {questionData.title ?? "Same-Parity Pair Finder"}
            </h3>

            <p className="oewrc-subtitle">
              Find the two numbers that have the same parity.
            </p>
          </div>
        </div> */}

        <div className="oewrc-number-grid">
          {numbers.map((number, index) =>
            renderChoice(String(number), index, true)
          )}
        </div>

        <div className="oewrc-selection-hint">
          <span className="oewrc-hint-icon">💡</span>

          Select exactly two numbers.

          <span className="oewrc-selection-count">
            {selectedAnswers.length}/
            {questionData.maxSelections ?? 2} selected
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

      <p>
        {questionType || "Missing questionType in QuestionDataJson"}
      </p>

      <p className="oewrc-error-detail">
        Renderer key: {String(questionData.renderKey ?? "Not available")}
      </p>
    </div>
  );
}
