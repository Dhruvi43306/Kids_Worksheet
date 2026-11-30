"use client";

import "@/styles/worksheet.css";

export default function WriteGreetingCard({ data }: { data: any }) {
  const items = data?.items ?? [];

  return (
    <div className="fw-container fw-greeting-container">
      <h2 className="fw-title">{data?.title}</h2>
      <p className="fw-instruction">{data?.instruction}</p>

      <div className="fw-grid">
        {items.map((item: any, index: number) => (
          <div className="fw-card" key={`${item.topic}-${index}`}>
            <div className="fw-card-header">
              <span className="fw-number">{index + 1}</span>
              <h3 className="fw-topic">{item.topic}</h3>
            </div>

            {item.recipient && (
              <div className="fw-detail">
                <strong>Write to:</strong> {item.recipient}
              </div>
            )}

            {item.purpose && (
              <div className="fw-detail">
                <strong>Purpose:</strong> {item.purpose}
              </div>
            )}

            {data?.showGuide && (
              <div className="fw-guide">
                {item.prompts?.length > 0 && (
                  <div className="fw-prompts">
                    <h4>Think about:</h4>
                    <ul>
                      {item.prompts.map((prompt: string, i: number) => (
                        <li key={i}>{prompt}</li>
                      ))}
                    </ul>
                  </div>
                )}

                {item.sentenceStarters?.length > 0 && (
                  <div className="fw-starters">
                    <h4>Helpful words:</h4>
                    {item.sentenceStarters.map(
                      (starter: string, i: number) => (
                        <div className="fw-starter" key={i}>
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
              }).map((_, i) => (
                <div className="fw-writing-line" key={i}></div>
              ))}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}