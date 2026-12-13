
"use client";

import React from "react";
import "@/styles/worksheet.css";

interface CountObjectsProps {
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

interface CountObjectsData {
  questionType?: string;
  count?: number;
  icon?: string;
  icons?: string[];
  options?: string[];
  selectionMode?: string;
}

export default function CountObjects({
  question,
  userAnswer = "",
  onAnswerChange,
  showAnswers = false,
}: CountObjectsProps) {
  let data: CountObjectsData = {};

  try {
    data =
      typeof question.questionDataJson === "string"
        ? JSON.parse(question.questionDataJson)
        : {};
  } catch {
    data = {};
  }

  const count = data.count ?? 0;

  const icons =
    data.icons?.length
      ? data.icons
      : Array(count).fill(data.icon || "⭐");

  const options = data.options?.length
    ? data.options
    : ["Odd", "Even"];

  const correctAnswer = question.correctAnswer ?? "";

  const isCorrect = userAnswer === correctAnswer;

  return (
    <div className="co-question">

      {/* Header */}
      <div className="co-header">
        <span className="co-question-number">
          Q{question.questionNumber ?? 1}
        </span>

        <div className="co-heading">
          <h3>
            {question.text ||
              "Count the objects. Is the number odd or even?"}
          </h3>

          <p>Look at all the objects and count carefully!</p>
        </div>
      </div>

      {/* Object Counting Area */}
      <div className="co-counting-card">

        <div className="co-card-top">
          <span className="co-card-label">
            🎯 COUNT THE OBJECTS
          </span>

          <span className="co-count-hint">
            Count one by one
          </span>
        </div>

        <div
          className="co-object-grid"
          aria-label={`${count} objects to count`}
        >
          {icons.map((icon, index) => (
            <div
              key={index}
              className="co-object-item"
              style={{
                animationDelay: `${index * 0.04}s`,
              }}
            >
              <span className="co-object-icon">
                {icon}
              </span>

              <span className="co-object-index">
                {index + 1}
              </span>
            </div>
          ))}
        </div>

        <div className="co-count-footer">
          <span>🔍 How many objects can you count?</span>
          <span className="co-total-count">
            {count} Objects
          </span>
        </div>

      </div>

      {/* Answer Options */}
      <div className="co-answer-section">
        <div className="co-answer-heading">
          <h4>Is the number Odd or Even?</h4>
          <span>Choose one answer</span>
        </div>

        <div className="co-options">
          {options.map((option) => {
            const selected = userAnswer === option;
            const correct = option === correctAnswer;

            let className = "co-option";

            if (selected) {
              className += " co-option-selected";
            }

            if (showAnswers && correct) {
              className += " co-option-correct";
            }

            if (showAnswers && selected && !correct) {
              className += " co-option-wrong";
            }

            return (
              <button
                key={option}
                type="button"
                className={className}
                onClick={() => onAnswerChange(option)}
                aria-pressed={selected}
              >
                <span className="co-option-icon">
                  {option === "Odd" ? "🔵" : "🟢"}
                </span>

                <span className="co-option-text">
                  {option}
                </span>

                {selected && (
                  <span className="co-selected-check">
                    ✓
                  </span>
                )}

                {showAnswers && correct && (
                  <span className="co-correct-label">
                    Correct
                  </span>
                )}
              </button>
            );
          })}
        </div>
      </div>

      {/* Feedback */}
      {showAnswers && (
        <div
          className={`co-feedback ${
            isCorrect
              ? "co-feedback-success"
              : "co-feedback-error"
          }`}
        >
          {isCorrect
            ? "🎉 Fantastic! You counted correctly!"
            : `💡 The correct answer is ${correctAnswer}.`}
        </div>
      )}

    </div>
  );
}
