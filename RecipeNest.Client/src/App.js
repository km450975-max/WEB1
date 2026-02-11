import React from 'react';
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import './styles/App.css';

function App() {
  return (
    <Router>
      <div className="App">
        <Routes>
          <Route path="/" element={<div>RecipeNest - Welcome</div>} />
          {/* Add more routes here */}
        </Routes>
      </div>
    </Router>
  );
}

export default App;

