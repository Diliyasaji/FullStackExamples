function Photo(){
    return(
        <div>
            <h4>Good picture!</h4>
        </div>
    )
};

function ProfileDetails(){
    const imageUrl = "https://images.unsplash.com/photo-1503023345310-bd7c1de61c7d?ixlib=rb-4.0.3&ixid=M3wxMjA3fDB8MHxzZWFyY2h8M3x8cHJvZmlsZSUyMHBpY3R1cmV8ZW58MHx8MHx8fDA%3D&w=1000&q=80";
    const name = "Diliya";
    return(
        <img src= {imageUrl} alt={name} width="200px" height="200px"/>
    )
}
export default function Profile(){
    return(
        <div>
            <h3>Profile Page</h3>
            <Photo/>
            <ProfileDetails/>
        </div>
    )
};