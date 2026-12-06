
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface FestivalCulturalQuestion {
  situation?: string;
  question?: string;
  options?: string[];
}

export default function SolveFestivalBasedCulturalQuestions({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    questions?: unknown;
    situation?: unknown;
    question?: unknown;
    options?: unknown;
  };

  const questions: FestivalCulturalQuestion[] =
    Array.isArray(questionData.questions)
      ? (questionData.questions as FestivalCulturalQuestion[])
      : [
          {
            situation: String(questionData.situation || ""),
            question: String(questionData.question || ""),
            options: Array.isArray(questionData.options)
              ? (questionData.options as string[])
              : [],
          },
        ];

  const answers: string[] = Array.isArray(userAnswer)
    ? userAnswer
    : [];

  return (
    <div className="festival-cultural-container">
      <p className="festival-cultural-instruction">
        {String(
          questionData.instruction ||
            "Read each situation carefully and choose the most suitable answer."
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
          <div className="festival-cultural-card" key={index}>
            <div className="festival-cultural-header">
              <span className="festival-cultural-number">
                Question {index + 1}
              </span>
              <span className="festival-cultural-icon">🎊</span>
            </div>

            <div className="festival-cultural-situation">
              <span className="festival-cultural-label">
                Situation
              </span>
              <p>{item.situation}</p>
            </div>

            <div className="festival-cultural-question">
              <span className="festival-cultural-question-label">
                Your Question
              </span>
              <p>{item.question}</p>
            </div>

            <div className="festival-cultural-options">
              {(item.options || []).map((option, optionIndex) => {
                const isSelected = selectedAnswer === option;

                const isCorrectOption =
                  option.trim().toLowerCase() ===
                  correctAnswer.trim().toLowerCase();

                let optionClass = "";

                if (showAnswers && isCorrectOption) {
                  optionClass = "festival-cultural-option-correct";
                } else if (
                  showAnswers &&
                  isSelected &&
                  !isCorrect
                ) {
                  optionClass = "festival-cultural-option-incorrect";
                } else if (!showAnswers && isSelected) {
                  optionClass = "festival-cultural-option-selected";
                }

                return (
                  <button
                    type="button"
                    key={optionIndex}
                    disabled={showAnswers}
                    className={`festival-cultural-option ${optionClass}`}
                    onClick={() => {
                      const updatedAnswers = [...answers];
                      updatedAnswers[index] = option;
                      onAnswerChange(updatedAnswers);
                    }}
                  >
                    <span className="festival-cultural-option-letter">
                      {String.fromCharCode(65 + optionIndex)}
                    </span>

                    <span>{option}</span>

                    {showAnswers && isCorrectOption && (
                      <span className="festival-cultural-check">✓</span>
                    )}
                  </button>
                );
              })}
            </div>

            {showAnswers && (
              <div
                className={`festival-cultural-feedback ${
                  isCorrect
                    ? "festival-cultural-feedback-right"
                    : "festival-cultural-feedback-wrong"
                }`}
              >
                {isCorrect
                  ? "✓ Correct! Well done!"
                  : `Correct answer: ${correctAnswer}`}
              </div>
            )}
          </div>
        );
      })}
    </div>
  );
}
