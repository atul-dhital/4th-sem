// The initialize function must be run each time a new page is loaded
Office.initialize = () => {
  // If needed, Office.js is ready to be called
};

// Add any UI-less function here
function buttonAction(event) {
  // Your code goes here
  
  // Be sure to indicate when the add-in function is complete
  event.completed();
}

// Register the function with Office
Office.actions.associate("buttonAction", buttonAction);
