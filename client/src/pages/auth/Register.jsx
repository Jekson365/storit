import { Stack } from "@mui/material";
import React, { useEffect,useState } from "react";
import { NavLink } from "react-router-dom";
import useRegister from "../hooks/auth/useRegister";
import MessageBox from "../../shared/errors/MessageBox";
import ConfirmCode from "../../shared/ConfirmCode";

function Register() {
  const { registerUser } = useRegister();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [username,setUserName] = useState("")
  const [confirmPassword, setConfirmPassword] = useState("");
  const [message,setMessage] = useState(null)
  const [data,setData] = useState(null)
  
  const handleSubmit  = async (e) => {
    e.preventDefault();

    if (password !== confirmPassword) {
      alert("პაროლები არ ემთხვევა");
      return;
    }

    const payload = {
      email,
      password,
      username
    };
    const data = await registerUser(payload);
    console.log(data)
    setMessage({message: data.data.result.data.message,status: data.data.result.data.status})
    setData(data.data.result.data)
    
  };

  return (
    <>
    {message && (<>
      <ConfirmCode open={message} setOpen={setMessage} data={data}/>
    </>)}
      <div className="in-center">
      <div className="auth-box">
        <form onSubmit={handleSubmit}>
          <Stack direction="column" alignItems="center" gap={3}>
            <div className="header-title">რეგისტრაცია</div>

            <input
              type="text"
              className="custom-input"
              placeholder="სახელი"
              value={username}
              onChange={(e) => setUserName(e.target.value)}
            />
            <input
              type="text"
              className="custom-input"
              placeholder="ელ-ფოსტა"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
            />

            <input
              type="password"
              className="custom-input"
              placeholder="პაროლი"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
            />

            <input
              type="password"
              className="custom-input"
              placeholder="გაიმეორეთ პაროლი"
              value={confirmPassword}
              onChange={(e) => setConfirmPassword(e.target.value)}
            />

            <div className="alert-text">
              <NavLink to="/login">მაქვს მომხმარებელი</NavLink>
            </div>

            <button className="custom-button" type="submit">
              რეგისტრაცია
            </button>
          </Stack>
        </form>
      </div>
    </div>
    </>
  );
}

export default Register;
