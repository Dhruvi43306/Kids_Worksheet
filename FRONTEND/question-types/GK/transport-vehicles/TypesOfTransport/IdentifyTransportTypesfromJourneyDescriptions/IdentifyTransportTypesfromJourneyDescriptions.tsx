"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface JourneyQuestion {
  journeyDescription?: string;
  options?: string[];
}

const IdentifyTransportTypesfromJourneyDescriptions: React.FC<
  QuestionRendererProps
> = ({
  data,
  userAnswer,
  onAnswerChange,
  showAnswers,
  correctAnswers,
}) => {
  const questionData = data as unknown as {
    instruction?: unknown;
    questions?: unknown;
  };
  const questions: JourneyQuestion[] = Array.isArray(questionData.questions)
    ? (questionData.questions as JourneyQuestion[])
    : [];

  const answers = correctAnswers || [];

  const currentAnswers: Record<number, string> =
    userAnswer && typeof userAnswer === "object" ? userAnswer : {};

  const handleAnswer = (index: number, answer: string) => {
    onAnswerChange({
      ...currentAnswers,
      [index]: answer,
    });
  };

  return (
    <div className="transport-journey-container">
      <p className="transport-journey-instruction">
        {String(
          questionData.instruction ||
            "Read each journey description and identify the transport type."
        )}
      </p>

      {questions.map((item, index) => {
        const selected = currentAnswers[index] || "";
        const correct = answers[index] || "";

        return (
          <div className="transport-journey-card" key={index}>
            <div className="transport-journey-number">
              Question {index + 1}
            </div>

            <p className="transport-journey-description">
              {String(item.journeyDescription || "")}
            </p>

            <div className="transport-journey-options">
              {(Array.isArray(item.options) ? item.options : []).map(
                (option) => {
                  const isSelected = selected === option;
                  const isCorrect = correct === option;

                  let optionClass = "transport-journey-option";

                  if (showAnswers && isCorrect) {
                    optionClass += " correct";
                  } else if (showAnswers && isSelected && !isCorrect) {
                    optionClass += " incorrect";
                  } else if (isSelected) {
                    optionClass += " selected";
                  }

                  return (
                    <button
                      type="button"
                      key={option}
                      className={optionClass}
                      onClick={() => handleAnswer(index, option)}
                      disabled={showAnswers}
                    >
                      {option}

                      {showAnswers && isCorrect && (
                        <span> ✓</span>
                      )}

                      {showAnswers && isSelected && !isCorrect && (
                        <span> ✗</span>
                      )}
                    </button>
                  );
                }
              )}
            </div>

            {showAnswers && (
              <p className="transport-journey-feedback">
                Correct answer: {correct || "Not available"}
              </p>
            )}
          </div>
        );
      })}
    </div>
  );
};

export default IdentifyTransportTypesfromJourneyDescriptions;