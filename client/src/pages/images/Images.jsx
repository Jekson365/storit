import React, { useEffect, useState } from "react";
import back from '../../../public/upload.svg'

import { Box, CircularProgress, Grid, Stack } from "@mui/material";
import { useAuth } from "../hooks/auth/AuthProvider";
import CurrentImage from "../folderImages/CurrentImage";
import { useCurrentImage } from "../hooks/images/useCurrentImage";

function Images({ data,Pagination }) {
  const [open, setOpen] = useState(false);
  const [detailedOpened,setDetailedOpened] = useState(false);
  const {currentImageLoading,currentImage,getCurrentImage} = useCurrentImage()
  const { user } = useAuth();

  const handleDetails = async (id) => {
    await getCurrentImage(id)
    setDetailedOpened(true)
  }

  const handleBack = () => {
    window.location.href = "/"
  }
 
  return (
    <>
    {detailedOpened && (<>
        <div
        style={{
          position:"fixed",
          top:"0",
          left:"0",
          width:"100%",
          height:"100%",
          background:"rgba(0,0,0,0.3)",
          display:"flex",
          justifyContent:"center",
          alignItems:"center"
        }}
        >
          {<CircularProgress/>}
        </div>
        </>)}
      {detailedOpened && <div className="backdrop"
      style={{
        display:"block"
      }}
        onClick={()=> setDetailedOpened(false)}
      ></div>}

      {detailedOpened && <CurrentImage data={currentImage}/>}
      <div className="in-center">
        <Stack direction={"column"} alignItems={"flex-start"} gap={"30px"}>
          <Stack
            direction={"row"}
            justifyContent={"space-between"}
            width={"100%"}
            >
            <Stack direction={"column"} alignItems={"flex-start"}>
              <div className="header-title" style={{ fontSize: "40px" }}>
                {data?.data.name}
              </div>
              <div className="header-title">{data?.data.images.length} ფოტო</div>
              <div className="control"
                style={{
                  width:"30px",
                  marginTop:"15px",
                  height:"30px",
                  transform:"rotate(-90deg)"
                }}
                onClick={handleBack}
              >
                <img
                width={"100%"}
                height={"100%"}
                objectFit="cover"
                src={back}
                />
              </div>  
            </Stack>
            <h3
            className="header-title" style={{ fontWeight: "bold",position:"relative"}}>
              {data?.data.folderSize} MB
              {/* <div className="sign"
                style={{
                  position:"absolute",
                  bottom:"66px",
                  left:"-5px",
                  width:"50px",
                  height:"20px",
                  display:"flex",
                  alignItems:'center',
                  justifyContent:"center",
                }} 
              >
                {Math.floor(data?.data.folderSize / 1000,4)}MB
              </div> */}
            </h3>
          </Stack>
          <div
            style={{
              height: "700px",
              overflowY: "scroll",
              width: "860px",
            }}
            className="hide-scrollbar"
          >
            <Grid
              container
              xs={12} sm={6} md={4}
              spacing={2}
            >
              {data &&
                data.data.images.map((item, index) => (
                  <Grid key={index} size={4}>
                    <Box
                      onClick={()=>handleDetails(item.id)}
                      className="image-box"
                      sx={{
                        borderRadius: "2px",
                        overflow: "hidden",
                        boxShadow: 1,
                      }}
                    >
                      <img
                        src={`${import.meta.env.VITE_API}/uploads/${
                          data.data.id
                        }/low/${item.path}`}
                        alt={`img-${index}`}
                        style={{
                          width: "100%",
                          height: "100%",
                          objectFit: "cover",
                          display: "block",
                        }}
                      />
                    </Box>
                </Grid>
                ))}
            </Grid>
          </div>
            <Pagination/>
        </Stack>
      </div>
    </>
  );
}

export default Images;
