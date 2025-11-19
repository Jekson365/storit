import { Grid, Box, Typography, Stack } from "@mui/material";
import folder from "../../../public/folder.svg";
import React, { createContext, useEffect, useState } from "react";
import Controls from "../../shared/Controls";
import NewFolder from "../../shared/modals/NewFolder";
import { useFolders } from "../hooks/folders/useFolders";
import { useAuth } from "../hooks/auth/AuthProvider";
import { useCurrentUser } from "../hooks/auth/useCurrentUser";

export const ControlContext = createContext({});

function Home() {
    const [open,setOpen] = useState(false)
    const {user} = useAuth(); 
    const {getFolders,result} = useFolders();

    useEffect(()=> {
      setInterval(()=> {},1000)
      if (user) {
        getFolders(user?.id)
      }
    },[user])
  return (
    <>
      <ControlContext.Provider value={{open,setOpen}}>
        <div className="in-center">
          <NewFolder refreshGrid={getFolders} />
          <Controls setOpen={setOpen} />
          <Grid
            container
            spacing={5}
            sx={{
              display: "flex",
              justifyContent: "flex-start",
              alignItems: "flex-start",
              height: "fit-content",
              overflow:"scroll",
              width:"100%",
              height:"100%",
              maxHeight:"650px",
              "&::-webkit-scrollbar": {
                display:"none"
              }
            }}
          >
            {result && result.map((item, index) => (
              <Grid item key={index} md={4}>
                <Box className="grid-box" onClick={()=> window.location.href = "/folder/"+item.guid}>
                  <div className="content">
                    <Stack direction={"column"}>
                      <h5>{new Date(item.createDate).toLocaleString()}</h5>
                      <p
                      style={{
                        marginTop:"5px",
                        fontSize:"20px"
                      }}
                      >{item.name}</p>
                    </Stack>
                  </div>
                  <img width={"250px"} src={folder} />
                </Box>
              </Grid>
            ))}
          </Grid>
        </div>
      </ControlContext.Provider>
    </>
  );
}

export default Home;
