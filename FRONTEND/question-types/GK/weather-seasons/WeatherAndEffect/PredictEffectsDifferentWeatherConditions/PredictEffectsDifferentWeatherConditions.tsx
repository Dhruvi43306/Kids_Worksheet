"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function RelationshipBetweenWeatherDailyActivities({
  question,
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
  };

  const correctAnswer =
    correctAnswers?.[0] || String(question.correctAnswer || "");

  const selectedAnswer =
    typeof userAnswer === "string" ? userAnswer : "";

  const isCorrect =
    selectedAnswer.trim().toLowerCase() ===
    correctAnswer.trim().toLowerCase();

  return (
    <div className="weather-activity-container">
      <p className="weather-activity-instruction">
        {String(
          questionData.instruction ||
            "Explain how the weather affects daily activities."
        )}
      </p>

      <div className="weather-activity-card">
        <div className="weather-activity-header">
          <span className="weather-activity-number">
            Question
          </span>
        </div>

        <p className="weather-activity-situation">
          {String(question.questionText || "")}
        </p>

        <textarea
          className="weather-activity-input"
          placeholder="Write your answer here..."
          value={selectedAnswer}
          disabled={showAnswers}
          onChange={(event) =>
            onAnswerChange(event.target.value)
          }
        />

        {showAnswers && (
          <p
            className={`weather-activity-feedback ${
              isCorrect ? "right" : "wrong"
            }`}
          >
            {isCorrect
              ? "Correct! Well done."
              : `Correct answer: ${correctAnswer}`}
          </p>
        )}
      </div>
    </div>
  );
}