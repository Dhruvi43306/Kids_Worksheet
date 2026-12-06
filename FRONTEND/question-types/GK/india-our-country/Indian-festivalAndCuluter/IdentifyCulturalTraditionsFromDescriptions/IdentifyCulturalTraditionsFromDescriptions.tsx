
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface CulturalTraditionQuestion {
  description?: string;
  hint?: string;
  traditionName?: string;
}

export default function IdentifyCulturalTraditionsFromDescriptions({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    questions?: unknown;
    description?: unknown;
    hint?: unknown;
    traditionName?: unknown;
  };

  const questions: CulturalTraditionQuestion[] =
    Array.isArray(questionData.questions)
      ? (questionData.questions as CulturalTraditionQuestion[])
      : [
          {
            description: String(questionData.description || ""),
            hint: String(questionData.hint || ""),
            traditionName: String(questionData.traditionName || ""),
          },
        ];

  const answers: string[] = Array.isArray(userAnswer)
    ? userAnswer
    : [];

  return (
    <div className="culture-tradition-container">
      <p className="culture-tradition-instruction">
        {String(
          questionData.instruction ||
            "Read each description and identify the Indian cultural tradition."
        )}
      </p>

      {questions.map((item, index) => {
        const selectedAnswer = String(answers[index] || "");

        const correctAnswer =
          correctAnswers[index] || correctAnswers[0] || "";

        const isCorrect =
          selectedAnswer.trim().toLowerCase() ===
          correctAnswer.trim().toLowerCase();

        return (
          <div className="culture-tradition-card" key={index}>
            <div className="culture-tradition-header">
              <span className="culture-tradition-number">
                Question {index + 1}
              </span>

              <span className="culture-tradition-icon">🎭</span>
            </div>

            <div className="culture-tradition-description">
              <span className="culture-tradition-label">
                Cultural Description
              </span>

              <p>{item.description}</p>
            </div>

            <div className="culture-tradition-hint">
              <span className="culture-tradition-hint-label">
                💡 Hint
              </span>

              <p>{item.hint}</p>
            </div>

            <div className="culture-tradition-answer-section">
              <label className="culture-tradition-answer-label">
                Identify the tradition
              </label>

              <input
                type="text"
                value={selectedAnswer}
                placeholder="Enter tradition name..."
                disabled={showAnswers}
                className={`culture-tradition-input ${
                  showAnswers
                    ? isCorrect
                      ? "culture-tradition-correct"
                      : "culture-tradition-incorrect"
                    : ""
                }`}
                onChange={(event) => {
                  const updatedAnswers = [...answers];
                  updatedAnswers[index] = event.target.value;
                  onAnswerChange(updatedAnswers);
                }}
              />
            </div>

            {showAnswers && (
              <div
                className={`culture-tradition-feedback ${
                  isCorrect
                    ? "culture-tradition-feedback-right"
                    : "culture-tradition-feedback-wrong"
                }`}
              >
                {isCorrect
                  ? "✓ Correct! Great job!"
                  : `Correct answer: ${correctAnswer}`}
              </div>
            )}
          </div>
        );
      })}
    </div>
  );
}
