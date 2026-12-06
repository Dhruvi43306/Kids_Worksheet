
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function IdentifyWeatherUsingWrittenClues({
  question,
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    clues?: unknown;
    options?: unknown;
  };

  const clues: string[] = Array.isArray(questionData.clues)
    ? questionData.clues.map((clue: unknown) => String(clue))
    : [];

  const options: string[] = Array.isArray(questionData.options)
    ? questionData.options.map((option: unknown) => String(option))
    : [];

  const selectedAnswer = String(userAnswer || "");
  const correctAnswer = correctAnswers[0] || "";

  const isCorrect =
    selectedAnswer.trim().toLowerCase() ===
    correctAnswer.trim().toLowerCase();

  return (
    <div className="weather-clue-container">
      <p className="weather-clue-instruction">
        {String(
          questionData.instruction ||
            "Read all the clues and identify the weather condition."
        )}
      </p>

      <div className="weather-clue-card">
        <div className="weather-clue-header">
          <span className="weather-clue-number">
            Identify the Weather
          </span>

          <span className="weather-clue-icon">🌤️</span>
        </div>

        <h4 className="weather-clue-title">
          {String(question.questionText || "What is the weather?")}
        </h4>

        <div className="weather-clue-list">
          {clues.map((clue, clueIndex) => (
            <div className="weather-clue-item" key={clueIndex}>
              <span className="weather-clue-bullet">
                {clueIndex + 1}
              </span>

              <p>{clue}</p>
            </div>
          ))}
        </div>

        <div className="weather-clue-answer-section">
          <label className="weather-clue-label">
            Choose the correct weather
          </label>

          <div className="weather-clue-options">
            {options.map((option, optionIndex) => {
              const isSelected = selectedAnswer === option;

              const isCorrectOption =
                option.trim().toLowerCase() ===
                correctAnswer.trim().toLowerCase();

              let optionClass = "weather-clue-input";

              if (showAnswers && isCorrectOption) {
                optionClass += " weather-clue-correct";
              } else if (
                showAnswers &&
                isSelected &&
                !isCorrectOption
              ) {
                optionClass += " weather-clue-incorrect";
              } else if (isSelected) {
                optionClass += " selected";
              }

              return (
                <button
                  type="button"
                  key={optionIndex}
                  className={optionClass}
                  disabled={showAnswers}
                  onClick={() => onAnswerChange(option)}
                >
                  {String.fromCharCode(65 + optionIndex)}. {option}

                  {showAnswers && isCorrectOption && " ✓"}

                  {showAnswers && isSelected && !isCorrectOption && " ✗"}
                </button>
              );
            })}
          </div>
        </div>

        {showAnswers && (
          <div
            className={`weather-clue-feedback ${
              isCorrect
                ? "weather-clue-feedback-right"
                : "weather-clue-feedback-wrong"
            }`}
          >
            {isCorrect
              ? "✓ Correct! Well done."
              : `Correct answer: ${correctAnswer || "Not available"}`}
          </div>
        )}
      </div>
    </div>
  );
}
