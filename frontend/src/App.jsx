import { useState } from "react";

const API_BASE = import.meta.env.VITE_API_BASE_URL ?? "https://localhost:7042";

export default function App() {
    const [targetRole, setTargetRole]     = useState("");
    const [currentSkills, setCurrentSkills] = useState("");
    const [result, setResult]             = useState(null);
    const [loading, setLoading]           = useState(false);
    const [error, setError]               = useState("");

    const handleSubmit = async () => {
        setLoading(true);
        setError("");
        setResult(null);
        try {
            const res = await fetch(`${API_BASE}/api/skillgap/analyze`, {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ targetRole, currentSkills }),
            });
            if (!res.ok) throw new Error("API error");
            const data = await res.json();
            setResult(data);
        } catch {
            setError("Failed to get response. Is the API running?");
        } finally {
            setLoading(false);
        }
    };

    return (
        <div style={{ maxWidth: 600, margin: "40px auto", fontFamily: "sans-serif", padding: "0 16px" }}>
            <h2>Skill Gap Analyzer</h2>

            <label>Target Role</label>
            <input
                style={inputStyle}
                value={targetRole}
                onChange={(e) => setTargetRole(e.target.value)}
                placeholder="e.g. AI Agent Developer"
            />

            <label>Current Skills (comma separated)</label>
            <input
                style={inputStyle}
                value={currentSkills}
                onChange={(e) => setCurrentSkills(e.target.value)}
                placeholder="e.g. C#, Python, SQL"
            />

            <button
                style={btnStyle}
                onClick={handleSubmit}
                disabled={loading || !targetRole || !currentSkills}
            >
                {loading ? "Analyzing..." : "Analyze"}
            </button>

            {error && <p style={{ color: "red" }}>{error}</p>}

            {result && (
                <div style={{ marginTop: 24 }}>
                    <Section title="Missing Skills"            items={result.missingSkills} />
                    <Section title="Courses to Take"           items={result.coursesToTake} />
                    <Section title="Certification Suggestions" items={result.certificationSuggestions} />
                </div>
            )}
        </div>
    );
}

function Section({ title, items }) {
    return (
        <div style={{ marginBottom: 16 }}>
            <h4 style={{ marginBottom: 6 }}>{title}</h4>
            <ul style={{ margin: 0, paddingLeft: 20 }}>
                {items?.map((item, i) => <li key={i}>{item}</li>)}
            </ul>
        </div>
    );
}

const inputStyle = {
    display: "block", width: "100%", padding: "8px", marginBottom: 12,
    marginTop: 4, boxSizing: "border-box", fontSize: 14,
};

const btnStyle = {
    padding: "8px 20px", fontSize: 14, cursor: "pointer",
};
