import React ,{useState} from 'react';
import {Counter} from './Counter';
import {Welcome} from './Home';

// event handling
export function Login(props){

    const[isLoggedIn,setIsLoggedIn] = useState(false);
    function handleLogin(){
        console.log("Login Success");
        setIsLoggedIn(true);
        
    }
    return (
        <>
        {isLoggedIn? <h2> Welcome back {props.name}</h2> : <h2> please login</h2>}
        <button onClick = {handleLogin}>Login</button>
        <Counter/>
        </>
        
    );
}