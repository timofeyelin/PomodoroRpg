import { useState } from 'react'
import './App.css'
import { HomePage } from '../pages/Homepage/Homepage'
import { Demo } from '../pages/Homepage/Demo'
import { Session } from '../pages/Homepage/Session'
function App() {
  

  return (
    <>
      <div>
        <HomePage/>
        <Session/>
      </div>
      
    </>
  )
}

export default App
