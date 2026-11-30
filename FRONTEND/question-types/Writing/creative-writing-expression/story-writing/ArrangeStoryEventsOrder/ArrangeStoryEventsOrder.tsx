"use client";

import "@/styles/worksheet.css";

export default function ArrangeStoryEventsOrder({
    data
}: {
    data: any;
}) {
    const items = data?.items ?? [];

    return (
        <div className="aseo-container">
            <h2 className="aseo-title">Arrange the Story Events</h2>

            <p className="aseo-instruction">
                Read the events and number them in the correct order.
            </p>

            <div className="aseo-list">
                {items.map((item: any, index: number) => (
                    <div className="aseo-card" key={index}>
                        <div className="aseo-number">
                            Story {index + 1}
                        </div>

                        {item.storyTitle && (
                            <h3 className="aseo-story-title">
                                {item.storyTitle}
                            </h3>
                        )}

                        <div className="aseo-events">
                            {item.events?.map(
                                (event: string, i: number) => (
                                    <div
                                        className="aseo-event"
                                        key={i}
                                    >
                                        <div className="aseo-order-box" />

                                        <div className="aseo-event-text">
                                            {event}
                                        </div>
                                    </div>
                                )
                            )}
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}