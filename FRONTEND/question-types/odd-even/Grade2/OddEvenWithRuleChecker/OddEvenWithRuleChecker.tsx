
"use client";

import React, { useMemo } from "react";
import "@/styles/worksheet.css";

type QuestionData = {
  renderKey?: string;
  questionType: string;
  title: string;
  rule?: string;
  numberA?: number;
  numberB?: number;
  firstNumber?: number;
  secondNumber?: number;
  statement?: string;
  options?: string[];
  numbers?: number[];
  rows?: {
    numberA: number;
    numberB: number;
    operation: string;
    resultParity: string;
    isMissing: boolean;
  }[];
  columns?: string[];
  selectionMode?: string;
  minSelections?: number;
  maxSelections?: number;
};

interface OddEvenWithRuleCheckerProps {
  questionData: QuestionData | string;
  userAnswer?: string | string[] | null;
  onAnswerChange: (answer: string | string[]) => void;
  correctAnswers?: unknown;
  showAnswers?: boolean;
}

export default function OddEvenWithRuleChecker({
  questionData,
  userAnswer,
  onAnswerChange,
  correctAnswers,
  showAnswers = false,
}: OddEvenWithRuleCheckerProps) {
  const data: QuestionData = useMemo(() => {
    return typeof questionData === "string"
      ? JSON.parse(questionData)
      : questionData;
  }, [questionData]);

  const selected = useMemo(() => {
    if (Array.isArray(userAnswer)) return userAnswer;

    if (typeof userAnswer === "string") {
      try {
        const parsed = JSON.parse(userAnswer);
        if (Array.isArray(parsed)) return parsed.map(String);
      } catch {
        return userAnswer ? [userAnswer] : [];
      }
    }

    return [];
  }, [userAnswer]);

  const correct = useMemo(() => {
    if (Array.isArray(correctAnswers)) {
      return correctAnswers.map(String);
    }

    if (typeof correctAnswers === "string") {
      try {
        const parsed = JSON.parse(correctAnswers);
        return Array.isArray(parsed)
          ? parsed.map(String)
          : [String(parsed)];
      } catch {
        return [correctAnswers];
      }
    }

    return [];
  }, [correctAnswers]);

  const multiple =
    data.questionType === "ODD_EVEN_SAME_PARITY_PAIR";

  const selectAnswer = (value: string) => {
    if (showAnswers) return;

    if (!multiple) {
      onAnswerChange(value);
      return;
    }

    let updated = [...selected];

    if (updated.includes(value)) {
      updated = updated.filter((item) => item !== value);
    } else if (updated.length < (data.maxSelections ?? 2)) {
      updated.push(value);
    }

    onAnswerChange(JSON.stringify(updated));
  };

  const isSelected = (value: string) =>
    selected.includes(value);

  const isCorrect = (value: string) =>
    correct.includes(value);

  const getNumberParity = (value: number) =>
    value % 2 === 0 ? "Even" : "Odd";

  const renderChoice = (value: string) => {
    const selectedValue = isSelected(value);
    const correctValue = isCorrect(value);

    return (
      <button
        key={value}
        type="button"
        className={[
          "oewrc-choice",
          selectedValue ? "oewrc-choice-selected" : "",
          showAnswers && correctValue ? "oewrc-choice-correct" : "",
          showAnswers && selectedValue && !correctValue
            ? "oewrc-choice-wrong"
            : "",
        ].join(" ")}
        onClick={() => selectAnswer(value)}
        disabled={showAnswers}
        aria-pressed={selectedValue}
      >
        <span className="oewrc-choice-value">{value}</span>

        {showAnswers && correctValue && (
          <span className="oewrc-correct-mark">✓</span>
        )}
      </button>
    );
  };

  return (
    <section className="oewrc-container">

      <header className="oewrc-header">
        <div className="oewrc-header-icon">🔢</div>

        <div>
          <h3 className="oewrc-title">{data.title}</h3>
          <p className="oewrc-subtitle">
            Think carefully and find the correct answer.
          </p>
        </div>
      </header>

      {/* 242 - RULE VALIDATION */}

      {data.questionType === "ODD_EVEN_RULE_VALIDATION" && (
        <div className="oewrc-rule-panel">
          <div className="oewrc-rule-label">
            <span>💡</span> PARITY RULE
          </div>

          <div className="oewrc-rule-content">
            {data.rule}
          </div>

          <p className="oewrc-instruction">
            Is this mathematical rule correct?
          </p>

          <div className="oewrc-choice-grid">
            {(data.options ?? ["True", "False"]).map(renderChoice)}
          </div>
        </div>
      )}

      {/* 243 - OPERATION TABLE */}

      {data.questionType === "ODD_EVEN_OPERATION_TABLE" && (
        <div className="oewrc-table-panel">
          <div className="oewrc-table-heading">
            Complete the missing parity
          </div>

          <div className="oewrc-table-scroll">
            <table className="oewrc-table">
              <thead>
                <tr>
                  {(data.columns ?? []).map((column) => (
                    <th key={column}>{column}</th>
                  ))}
                </tr>
              </thead>

              <tbody>
                {(data.rows ?? []).map((row, index) => (
                  <tr key={index}>
                    <td>{row.numberA}</td>
                    <td>{row.numberB}</td>
                    <td>{row.operation}</td>
                    <td>
                      <span className="oewrc-missing">
                        {row.resultParity}
                      </span>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          <div className="oewrc-choice-grid">
            {(data.options ?? ["Odd", "Even"]).map(renderChoice)}
          </div>
        </div>
      )}

      {/* 244 - CONSECUTIVE PAIR */}

      {data.questionType ===
        "ODD_EVEN_CONSECUTIVE_PAIR_REASONING" && (
        <div className="oewrc-consecutive-panel">
          <p className="oewrc-instruction">
            {data.statement}
          </p>

          <div className="oewrc-number-pair">
            {[data.firstNumber, data.secondNumber].map(
              (number, index) => (
                <React.Fragment key={number}>
                  <div className="oewrc-number-card">
                    <span className="oewrc-number-label">
                      Number {index + 1}
                    </span>

                    <strong>{number}</strong>

                    {showAnswers && (
                      <span className="oewrc-parity-label">
                        {getNumberParity(number!)}
                      </span>
                    )}
                  </div>

                  {index === 0 && (
                    <span className="oewrc-pair-arrow">↔</span>
                  )}
                </React.Fragment>
              )
            )}
          </div>

          <div className="oewrc-choice-grid">
            {(data.options ?? []).map(renderChoice)}
          </div>
        </div>
      )}

      {/* 245 - SAME PARITY PAIR */}

      {data.questionType === "ODD_EVEN_SAME_PARITY_PAIR" && (
        <div className="oewrc-pair-panel">
          <div className="oewrc-selection-info">
            <span>🎯</span>
            Select exactly two numbers with the same parity.
          </div>

          <div className="oewrc-number-grid">
            {(data.numbers ?? []).map((number) => {
              const value = String(number);
              const active = isSelected(value);

              return (
                <button
                  type="button"
                  key={number}
                  disabled={showAnswers}
                  onClick={() => selectAnswer(value)}
                  className={[
                    "oewrc-number-option",
                    active ? "oewrc-number-active" : "",
                    showAnswers && isCorrect(value)
                      ? "oewrc-number-correct"
                      : "",
                    showAnswers && active && !isCorrect(value)
                      ? "oewrc-number-wrong"
                      : "",
                  ].join(" ")}
                >
                  <strong>{number}</strong>

                  {showAnswers && (
                    <span>{getNumberParity(number)}</span>
                  )}

                  {active && !showAnswers && (
                    <span className="oewrc-selected-tick">✓</span>
                  )}
                </button>
              );
            })}
          </div>

          <div className="oewrc-selection-count">
            Selected: {selected.length}/2
          </div>
        </div>
      )}

      {showAnswers && (
        <div className="oewrc-answer-panel">
          <span>✓</span>
          <div>
            <strong>Correct answer</strong>
            <p>
              {correct.length > 0
                ? correct.join(" and ")
                : "Check the correct answer."}
            </p>
          </div>
        </div>
      )}
    </section>
  );
}
