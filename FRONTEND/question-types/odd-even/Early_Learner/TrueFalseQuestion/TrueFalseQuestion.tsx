
"use client";

import React from "react";
import "@/styles/worksheet.css";

interface TrueFalseProps {
  question: {
    questionNumber?: number;
    text?: string;
    questionDataJson?: string;
    correctAnswer?: string;
  };
  userAnswer?: string;
  onAnswerChange: (answer: string) => void;
  correctAnswers?: boolean;
  showAnswers?: boolean;
}

interface TrueFalseData {
  questionType?: string;
  number?: number;
  statement?: string;
  options?: string[];
  selectionMode?: string;
}

export default function TrueFalse({
  question,
  userAnswer = "",
  onAnswerChange,
  correctAnswers = false,
  showAnswers = false,
}: TrueFalseProps) {
  let data: TrueFalseData = {};

  try {
    data =
      typeof question.questionDataJson === "string"
        ? JSON.parse(question.questionDataJson)
        : {};
  } catch {
    data = {};
  }

  const options = data.options?.length
    ? data.options
    : ["True", "False"];

  const correctAnswer = question.correctAnswer ?? "";

  return (
    <div className="tf-question">
      <div className="tf-question-header">
        <span className="tf-question-number">
          Q{question.questionNumber ?? 1}
        </span>

        <span className="tf-question-title">
          {question.text || "Is the statement true or false?"}
        </span>
      </div>

      <div className="tf-statement-card">
        <div className="tf-statement-icon">🤔</div>

        <div className="tf-statement-content">
          <span className="tf-statement-label">Read carefully</span>

          <h3 className="tf-statement-text">
            {data.statement || "Read the statement and choose your answer."}
          </h3>

          {data.number !== undefined && (
            <span className="tf-number-display">
              Number: {data.number}
            </span>
          )}
        </div>
      </div>

      <div className="tf-options">
        {options.map((option) => {
          const selected = userAnswer === option;
          const isCorrect = option === correctAnswer;

          let optionClass = "tf-option";

          if (selected) optionClass += " tf-option-selected";

          if (showAnswers && isCorrect) {
            optionClass += " tf-option-correct";
          }

          if (
            showAnswers &&
            selected &&
            !isCorrect
          ) {
            optionClass += " tf-option-wrong";
          }

          return (
            <button
              key={option}
              type="button"
              className={optionClass}
              onClick={() => onAnswerChange(option)}
              aria-pressed={selected}
            >
              <span className="tf-option-radio">
                {selected && <span />}
              </span>

              <span className="tf-option-text">{option}</span>

              <span className="tf-option-emoji">
                {option === "True" ? "✓" : "✕"}
              </span>

              {showAnswers && isCorrect && (
                <span className="tf-correct-label">
                  Correct
                </span>
              )}
            </button>
          );
        })}
      </div>

      {showAnswers && (
        <div
          className={`tf-feedback ${
            userAnswer === correctAnswer
              ? "tf-feedback-success"
              : "tf-feedback-error"
          }`}
        >
          {userAnswer === correctAnswer
            ? "🎉 Excellent! Your answer is correct."
            : `The correct answer is ${correctAnswer}.`}
        </div>
      )}
    </div>
  );
}
