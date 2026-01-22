const express = require("express");
const cors = require("cors");

const app = express();
app.use(express.json());
app.use(cors());

let fours = [];

app.get("/fours", (req, res) => {
    res.json(fours);
});

app.get("/fours/:id", (req, res) => {
    const id = parseInt(req.params.id);

    if (isNaN(id) || id < 0 || id >= fours.length) {
        return res.status(404).json({ error: "Not found" });
    }

    res.json(fours[id]);
});

app.post("/fours", (req, res) => {
    const data = req.body;

    if (!Array.isArray(data) || data.length !== 4 || !data.every(n => Number.isInteger(n))) {
        return res.status(400).json({ error: "Invalid data" });
    }

    if (fours.some(f => JSON.stringify(f) === JSON.stringify(data))) {
        return res.status(400).json({ error: "Already exists" });
    }

    fours.push(data);
    res.json({ success: true, id: fours.length - 1 });
});

app.listen(3000, () => console.log("Server running on http://localhost:3000"));
