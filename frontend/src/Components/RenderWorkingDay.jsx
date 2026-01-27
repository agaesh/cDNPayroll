import '../css/RenderWorkingDayCss.css'; 

const daysMap = ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"];

const RenderWorkingDays = (count) => {
    console.log("WorkingDays:", count);   // 👈 here
    return daysMap.slice(0, count).map(day => (
        <span key={day} className="day-pill">{day}</span>
    ));
};

export default RenderWorkingDays;