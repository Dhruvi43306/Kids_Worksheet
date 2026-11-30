"use client";

import "@/styles/worksheet.css";

interface InvitationItem {
  topic?: string;
  event?: string;
  recipient?: string;
  purpose?: string;
  prompts?: string[];
  sentenceStarters?: string[];
  writingLines?: number;
}

interface InvitationData {
  title?: string;
  instruction?: string;
  showGuide?: boolean;
  items?: InvitationItem[];
}

export default function WriteSimpleInvitation({
  data,
}: {
  data: InvitationData;
}) {
  // Debug the data received by this component
console.log("WRITE SIMPLE INVITATION DATA:", data);
console.log("DATA JSON:", JSON.stringify(data, null, 2));
console.log("DATA ITEMS:", data?.items);
  const items = data?.items ?? [];

  return (
    <div className="fw-container fw-invitation-container">
      {data?.title && (
        <h2 className="fw-title">
          {data.title}
        </h2>
      )}

      {data?.instruction && (
        <p className="fw-instruction">
          {data.instruction}
        </p>
      )}

      <div className="fw-grid">
        {items.map((item, index) => (
          <div
            className="fw-card"
            key={`${item.topic ?? "invitation"}-${index}`}
          >
            <div className="fw-card-header">
              <span className="fw-number">
                {index + 1}
              </span>

              <h3 className="fw-topic">
                {item.topic ?? "Write an Invitation"}
              </h3>
            </div>

            {item.event && (
              <div className="fw-detail">
                <strong>Event:</strong> {item.event}
              </div>
            )}

            {item.recipient && (
              <div className="fw-detail">
                <strong>Invite:</strong> {item.recipient}
              </div>
            )}

            {item.purpose && (
              <div className="fw-detail">
                <strong>Purpose:</strong> {item.purpose}
              </div>
            )}

            {data?.showGuide && (
              <div className="fw-guide">
                {item.prompts && item.prompts.length > 0 && (
                  <div className="fw-prompts">
                    <h4>Think about:</h4>

                    <ul>
                      {item.prompts.map((prompt, promptIndex) => (
                        <li key={promptIndex}>
                          {prompt}
                        </li>
                      ))}
                    </ul>
                  </div>
                )}

                {item.sentenceStarters &&
                  item.sentenceStarters.length > 0 && (
                    <div className="fw-starters">
                      <h4>Helpful words:</h4>

                      {item.sentenceStarters.map(
                        (starter, starterIndex) => (
                          <div
                            className="fw-starter"
                            key={starterIndex}
                          >
                            {starter}
                          </div>
                        )
                      )}
                    </div>
                  )}
              </div>
            )}

            <div className="fw-writing">
              {Array.from({
                length: item.writingLines ?? 4,
              }).map((_, lineIndex) => (
                <div
                  className="fw-writing-line"
                  key={lineIndex}
                />
              ))}
            </div>
          </div>
        ))}
      </div>

      {items.length === 0 && (
        <div className="fw-empty">
          No invitation activities available.
        </div>
      )}
    </div>
  );
}