"use client";

import "@/styles/worksheet.css";

export default function WriteAboutYourself({ data }: { data: any }) {
    const items = data?.items ?? [];

    return (
        <div className="ways-container">
            <h2 className="ways-title">
                {data?.title ?? "Write About Yourself"}
            </h2>

            <p className="ways-instruction">
                {data?.instruction ?? "Write about yourself."}
            </p>

            <div className="ways-grid">
                {items.map((item: any, index: number) => (
                    <div className="ways-card" key={index}>
                        <div className="ways-number">
                            {index + 1}.
                        </div>

                        <div className="ways-topic">
                            {item.topic}
                        </div>

                        {data?.showGuide && item.prompts?.length > 0 && (
                            <div className="ways-prompts">
                                {item.prompts.map(
                                    (prompt: string, i: number) => (
                                        <div className="ways-prompt" key={i}>
                                            {prompt}
                                        </div>
                                    )
                                )}
                            </div>
                        )}

                        {data?.showGuide && item.sentenceStarters?.length > 0 && (
                            <div className="ways-starters">
                                {item.sentenceStarters.map(
                                    (starter: string, i: number) => (
                                        <div className="ways-starter" key={i}>
                                            {starter}
                                        </div>
                                    )
                                )}
                            </div>
                        )}

                        <div className="ways-lines">
                            {Array.from({
                                length: item.writingLines ?? 3
                            }).map((_, i) => (
                                <div className="ways-line" key={i} />
                            ))}
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}