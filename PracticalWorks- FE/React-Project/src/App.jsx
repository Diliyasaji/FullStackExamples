import React from 'react'
import {Welcome} from './Components/Home';
import {Login} from './Components/Login';
import { TimedMessage } from './Components/TimedMessage';
import  Profile  from './Components/Profile';

const App = () => {
  return (
    <div>
      <Welcome name = "diliya"/>
      {/* <Login name = "diliya"/> */}
      <TimedMessage/>
      <Profile/>
    </div>
  )
}

export default App
