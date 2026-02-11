import React from "react";
import {Login} from './Login';

//for learning props
export function Welcome(props) {
  return(
    <><h1>Hello {props.name}</h1>
    <Login name = {props.name}/></>
    
  );
  
}

