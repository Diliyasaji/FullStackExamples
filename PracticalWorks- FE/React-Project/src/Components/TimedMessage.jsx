import React ,{useState , useEffect} from 'react';

export function TimedMessage(){
    const[message,setMessage] = useState("This is eg message");

    useEffect(() => {
        const timer = setTimeout(() =>{
            setMessage("this msg will be gone soon");
        }, 3000);
        return () => clearTimeout(timer);
    }, []);

    return(
        <>
        <h3> TimedMessage Component</h3>
        <p>{message}</p></>
        
    );
    
}