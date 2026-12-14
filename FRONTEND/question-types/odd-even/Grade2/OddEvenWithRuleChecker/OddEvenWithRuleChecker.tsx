
"use client";

import React from "react";
import "@/styles/worksheet.css";

interface OddEvenQuestionData {
  renderKey?: string;
  questionType?: string;
  QuestionType?: string;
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
  questionData?: OddEvenQuestionData | string;
}

interface OddEvenWithRuleCheckerProps {
  questionData?: OddEvenQuestionData | string | null;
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
} as const;

// --------------------------------------------------
// QUESTION DATA PARSER
// --------------------------------------------------

const parseQuestionData = (
  input: unknown
): OddEvenQuestionData => {
  let parsed: unknown = input;

  // Parse JSON string.
  if (typeof parsed === "string") {
    try {
      parsed = JSON.parse(parsed);
    } catch (error) {
      console.error("OddEven: Invalid question JSON:", error);
      return {};
    }
  }

  if (!parsed || typeof parsed !== "object" || Array.isArray(parsed)) {
    return {};
  }

  const object = parsed as Record<string, unknown>;

  // Support nested question data if the parent supplies it.
  if (object.questionData !== undefined) {
    return parseQuestionData(object.questionData);
  }

  if (object.QuestionDataJson !== undefined) {
    return parseQuestionData(object.QuestionDataJson);
  }

  return object as OddEvenQuestionData;
};

// --------------------------------------------------
// ANSWER PARSER
// --------------------------------------------------

const parseAnswerArray = (value: unknown): string[] => {
  if (Array.isArray(value)) {
    return value.map((item) => String(item));
  }

  if (typeof value === "string") {
    const trimmed = value.trim();

    if (!trimmed) return [];

    try {
      const parsed: unknown = JSON.parse(trimmed);

      if (Array.isArray(parsed)) {
        return parsed.map((item) => String(item));
      }
    } catch {
      // Normal single answer.
    }

    return [trimmed];
  }

  if (value !== null && value !== undefined) {
    return [String(value)];
  }

  return [];
};

const getSingleAnswer = (value: unknown): string => {
  const answers = parseAnswerArray(value);
  return answers[0] ?? "";
};

// --------------------------------------------------
// MAIN COMPONENT
// --------------------------------------------------

export default function OddEvenWithRuleChecker({
  questionData,
  userAnswer,
  onAnswerChange,
  correctAnswers,
  showAnswers = false,
}: OddEvenWithRuleCheckerProps) {
  const data = parseQuestionData(questionData);

  // Read question type only once.
  const questionType = String(
    data.questionType ??
    data.QuestionType ??
    ""
  ).trim().toUpperCase();

  const selectedAnswers = parseAnswerArray(userAnswer);
  const correctAnswerArray = parseAnswerArray(correctAnswers);
  const correctSingleAnswer = getSingleAnswer(correctAnswers);

  // Useful while testing the renderer.
  console.log("ODD EVEN RENDERER DEBUG:", {
    receivedQuestionData: questionData,
    parsedQuestionData: data,
    detectedQuestionType: questionType,
    selectedAnswers,
    correctAnswers: correctAnswerArray,
  });

  // --------------------------------------------------
  // ANSWER HELPERS
  // --------------------------------------------------

  const isSelected = (value: string) =>
    selectedAnswers.includes(value);

  const handleSingleAnswer = (value: string) => {
    if (showAnswers) return;
    onAnswerChange(value);
  };

  const handleMultipleAnswer = (value: string) => {
    if (showAnswers) return;

    let updated: string[];

    if (selectedAnswers.includes(value)) {
      updated = selectedAnswers.filter(
        (item) => item !== value
      );
    } else {
      const maximum = data.maxSelections ?? 2;

      if (selectedAnswers.length >= maximum) {
        return;
      }

      updated = [...selectedAnswers, value];
    }

    onAnswerChange(JSON.stringify(updated));
  };

  // --------------------------------------------------
  // CHOICE STYLES
  // --------------------------------------------------

  const getChoiceClass = (value: string) => {
    const selected = isSelected(value);
    const correct = correctAnswerArray.includes(value);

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

  // --------------------------------------------------
  // REUSABLE CHOICE BUTTON
  // --------------------------------------------------

  const renderChoice = (
    value: string,
    index: number,
    multiple = false
  ) => {
    const selected = isSelected(value);
    const correct = correctAnswerArray.includes(value);

    return (
      <button
        key={`${value}-${index}`}
        type="button"
        className={getChoiceClass(value)}
        onClick={() => {
          if (multiple) {
            handleMultipleAnswer(value);
          } else {
            handleSingleAnswer(value);
          }
        }}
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

        <span className="oewrc-choice-text">
          {value}
        </span>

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
          <span className="oewrc-card-label">
            MATH RULE
          </span>

          <p className="oewrc-rule-text">
            {data.rule ?? "Check the mathematical rule."}
          </p>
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

        {row ? (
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
        ) : (
          <p className="oewrc-instruction">
            Operation table data is unavailable.
          </p>
        )}

        <p className="oewrc-instruction">
          Is the result odd or even?
        </p>

        <div className="oewrc-choice-grid">
          {(data.options ?? ["Odd", "Even"]).map(
            (option, index) =>
              renderChoice(option, index)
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
          {[first, second].map((number, index) => {
            const value = String(number);
            const correct = correctSingleAnswer === value;

            return (
              <React.Fragment key={index}>
                <button
                  type="button"
                  className={getChoiceClass(value)}
                  onClick={() => handleSingleAnswer(value)}
                  disabled={showAnswers}
                  aria-pressed={isSelected(value)}
                >
                  <span className="oewrc-number">
                    {number}
                  </span>

                  <span className="oewrc-number-label">
                    Number {index + 1}
                  </span>

                  {showAnswers && correct && (
                    <span className="oewrc-result-icon">
                      ✓
                    </span>
                  )}
                </button>

                {index === 0 && (
                  <span className="oewrc-pair-arrow">
                    →
                  </span>
                )}
              </React.Fragment>
            );
          })}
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

          <span>Select exactly two numbers.</span>

          <span className="oewrc-selection-count">
            {selectedAnswers.length}/2 selected
          </span>
        </div>

        {showAnswers && (
          <div className="oewrc-feedback">
            <span>Correct pair:</span>

            <strong>
              {correctAnswerArray.join(" and ")}
            </strong>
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
        {questionType ||
          "Missing questionType in QuestionDataJson"}
      </p>

      <p className="oewrc-error-detail">
        Renderer key: {data.renderKey ?? "Not available"}
      </p>
    </div>
  );
}
