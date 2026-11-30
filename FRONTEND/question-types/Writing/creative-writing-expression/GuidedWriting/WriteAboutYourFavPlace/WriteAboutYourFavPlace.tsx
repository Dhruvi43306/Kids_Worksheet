"use client";

import "@/styles/worksheet.css";

export default function WriteAboutYourFavPlace({
    data
}: {
    data: any;
}) {
    const items = data?.items ?? [];

    return (
        <div className="wayp-container">
            <h2 className="wayp-title">
                {data?.title ?? "Write About Your Favourite Place"}
            </h2>

            <p className="wayp-instruction">
                {data?.instruction ?? "Write about your favourite place."}
            </p>

            <div className="wayp-grid">
                {items.map((item: any, index: number) => (
                    <div className="wayp-card" key={index}>
                        <div className="wayp-number">
                            {index + 1}.
                        </div>

                        <div className="wayp-topic">
                            {item.topic}
                        </div>

                        {data?.showGuide && item.prompts?.length > 0 && (
                            <div className="wayp-prompts">
                                {item.prompts.map(
                                    (prompt: string, i: number) => (
                                        <div className="wayp-prompt" key={i}>
                                            {prompt}
                                        </div>
                                    )
                                )}
                            </div>
                        )}

                        {data?.showGuide && item.sentenceStarters?.length > 0 && (
                            <div className="wayp-starters">
                                {item.sentenceStarters.map(
                                    (starter: string, i: number) => (
                                        <div className="wayp-starter" key={i}>
                                            {starter}
                                        </div>
                                    )
                                )}
                            </div>
                        )}

                        <div className="wayp-lines">
                            {Array.from({
                                length: item.writingLines ?? 3
                            }).map((_, i) => (
                                <div className="wayp-line" key={i} />
                            ))}
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}