
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type AnimalPairAnswer = {
  status?: string;
  correctHome?: string;
};

export default function CorrectIncorrectAnimalHomePair({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    pairs?: unknown;
  };

  const pairs = Array.isArray(questionData.pairs)
    ? questionData.pairs
    : [];

  const answers =
    userAnswer && typeof userAnswer === "object"
      ? userAnswer
      : {};

  // Parse the nested correct-answer JSON.
  let correctTable: {
    status: string;
    correctHome: string;
  }[] = [];

  try {
    const parsed = JSON.parse(String(correctAnswers[0] ?? "[]"));

    if (Array.isArray(parsed)) {
      correctTable = parsed;
    }
  } catch {
    console.log("Unable to parse animal-home correct answers");
  }

  const handleAnswerChange = (
    index: number,
    field: "status" | "correctHome",
    value: string
  ) => {
    const previousAnswer: AnimalPairAnswer =
      answers[index] ?? {};

    const updatedAnswers = {
      ...answers,
      [index]: {
        ...previousAnswer,
        [field]: value,
      },
    };

    onAnswerChange(updatedAnswers);
  };

  return (
    <div className="wrong-pair-wrapper">
      {/* Instruction */}
      <div className="wrong-pair-instruction">
        <span className="wrong-pair-instruction-icon">🔍</span>
        <p>
          {String(
            questionData.instruction ||
              "Look at each animal and its home. Find the incorrect pairs and correct them."
          )}
        </p>
      </div>

      {/* Animal Pairs */}
      <div className="wrong-pair-list">
        {pairs.map((pair: any, index: number) => {
          const correctAnswer = correctTable[index] ?? {
            status: "",
            correctHome: "",
          };

          const studentAnswer: AnimalPairAnswer =
            answers[index] ?? {};

          const selectedStatus = String(
            studentAnswer.status ?? ""
          );

          const selectedHome = String(
            studentAnswer.correctHome ?? ""
          );

          const statusCorrect =
            selectedStatus.toLowerCase() ===
            String(correctAnswer.status).toLowerCase();

          const homeCorrect =
            String(correctAnswer.status).toLowerCase() === "correct" ||
            selectedHome.trim().toLowerCase() ===
              String(correctAnswer.correctHome).trim().toLowerCase();

          const isCorrect = statusCorrect && homeCorrect;

          return (
            <div className="wrong-pair-card" key={index}>
              <div className="wrong-pair-card-header">
                <span className="wrong-pair-number">
                  {index + 1}
                </span>

                <span className="wrong-pair-animal-icon">
                  🐾
                </span>

                <strong>{String(pair.animal ?? "")}</strong>
              </div>

              <div className="wrong-pair-home">
                <span>🏡</span>
                <div>
                  <small>GIVEN HOME</small>
                  <strong>
                    {String(pair.givenHome ?? "")}
                  </strong>
                </div>
              </div>

              {!showAnswers ? (
                <>
                  <div className="wrong-pair-choice">
                    <label>Is this pair correct?</label>

                    <div className="wrong-pair-buttons">
                      {["Correct", "Incorrect"].map((status) => (
                        <button
                          type="button"
                          key={status}
                          className={`wrong-pair-choice-button ${
                            selectedStatus === status
                              ? status === "Correct"
                                ? "selected-correct"
                                : "selected-incorrect"
                              : ""
                          }`}
                          onClick={() =>
                            handleAnswerChange(
                              index,
                              "status",
                              status
                            )
                          }
                        >
                          {status === "Correct" ? "✓" : "✗"}{" "}
                          {status}
                        </button>
                      ))}
                    </div>
                  </div>

                  {selectedStatus === "Incorrect" && (
                    <div className="wrong-pair-correction">
                      <label>
                        Enter the correct home:
                      </label>

                      <input
                        type="text"
                        value={selectedHome}
                        placeholder="Write the correct home..."
                        onChange={(e) =>
                          handleAnswerChange(
                            index,
                            "correctHome",
                            e.target.value
                          )
                        }
                      />
                    </div>
                  )}
                </>
              ) : (
                <div className="wrong-pair-result">
                  <div className="wrong-pair-result-status">
                    <span>
                      {correctAnswer.status === "Correct"
                        ? "✓"
                        : "✗"}
                    </span>

                    <strong>
                      {correctAnswer.status || "Not available"}
                    </strong>
                  </div>

                  <p>
                    Correct Home:{" "}
                    <strong>
                      {correctAnswer.correctHome || "Not available"}
                    </strong>
                  </p>

                  {selectedStatus && (
                    <small>
                      Your answer: {selectedStatus}
                      {selectedStatus.toLowerCase() ===
                      String(correctAnswer.status).toLowerCase()
                        ? " ✓"
                        : " ✗"}
                    </small>
                  )}

                  {selectedStatus === "Incorrect" && selectedHome && (
                    <small>
                      Your corrected home: {selectedHome}
                      {homeCorrect ? " ✓" : " ✗"}
                    </small>
                  )}

                  <strong className="wrong-pair-final-result">
                    {isCorrect ? "Well done! 🎉" : "Check the correct answer above."}
                  </strong>
                </div>
              )}
            </div>
          );
        })}
      </div>

      <div className="wrong-pair-footer">
        🌟 Observe carefully before choosing your answer!
      </div>
    </div>
  );
}
