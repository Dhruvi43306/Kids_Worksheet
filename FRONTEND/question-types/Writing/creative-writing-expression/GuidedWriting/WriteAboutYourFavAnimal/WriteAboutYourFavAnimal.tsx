"use client";

import "@/styles/worksheet.css";

export default function WriteAboutYourFavAnimal({
    data
}: {
    data: any;
}) {
    const items = data?.items ?? [];

    return (
        <div className="waya-container">
            <h2 className="waya-title">
                {data?.title ?? "Write About Your Favourite Animal"}
            </h2>

            <p className="waya-instruction">
                {data?.instruction ?? "Write about your favourite animal."}
            </p>

            <div className="waya-grid">
                {items.map((item: any, index: number) => (
                    <div className="waya-card" key={index}>
                        <div className="waya-number">
                            {index + 1}.
                        </div>

                        <div className="waya-topic">
                            {item.topic}
                        </div>

                        {data?.showGuide && item.prompts?.length > 0 && (
                            <div className="waya-prompts">
                                {item.prompts.map(
                                    (prompt: string, i: number) => (
                                        <div className="waya-prompt" key={i}>
                                            {prompt}
                                        </div>
                                    )
                                )}
                            </div>
                        )}

                        {data?.showGuide && item.sentenceStarters?.length > 0 && (
                            <div className="waya-starters">
                                {item.sentenceStarters.map(
                                    (starter: string, i: number) => (
                                        <div className="waya-starter" key={i}>
                                            {starter}
                                        </div>
                                    )
                                )}
                            </div>
                        )}

                        <div className="waya-lines">
                            {Array.from({
                                length: item.writingLines ?? 3
                            }).map((_, i) => (
                                <div className="waya-line" key={i} />
                            ))}
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}