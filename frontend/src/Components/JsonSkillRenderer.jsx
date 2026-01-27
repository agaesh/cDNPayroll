import React from "react";

const JsonSkillRenderer = ({ skillData }) => {
    // Flatten JSON to array of strings
    const flattenJson = (data) => {
        let result = [];

        if (Array.isArray(data)) {
            data.forEach(item => {
                result = result.concat(flattenJson(item));
            });
        } else if (data && typeof data === "object") {
            Object.values(data).forEach(value => {
                result = result.concat(flattenJson(value));
            });
        } else if (data !== null && data !== undefined) {
            result.push(String(data)); // convert to string
        }

        return result;
    };

    let parsedData;

    try {
        parsedData =
            typeof skillData === "string" ? JSON.parse(skillData) : skillData;
    } catch {
        parsedData = skillData; // fallback if invalid JSON
    }

    const skillsArray = flattenJson(parsedData);

    // Join all skills into a single string
    const skillsString = skillsArray.join(", ");

    return <span className="skill-badge">{skillsString}</span>;
};

export default JsonSkillRenderer;
